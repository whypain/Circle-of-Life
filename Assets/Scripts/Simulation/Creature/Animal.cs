using UnityEngine;
using Simulation.GOAP;
using System.Collections.Generic;
using System;
using UnityEditor.Animations;

namespace Simulation.Creature
{
    public class Animal : MonoBehaviour, IAgent
    {
        [SerializeField] [Range(0f, 1f)] private float hunger = 0f;
        [SerializeField] [Range(0f, 1f)] private float thirst = 0f;
        [SerializeField] [Range(0f, 1f)] private float stress = 0f;
        [SerializeField] [Range(0f, 1f)] private float danger = 0f;
        [SerializeField] private bool hasTargetDebug;
        [SerializeField] private Vector3 targetPositionDebug;

        public float Hunger { get; private set; }
        public float Thirst { get; private set; }
        public float Stress { get; private set; }
        public float Danger { get; private set; }
        public bool HasStatesChanged { get; private set; }
        public ITarget Target { get; private set; }
        public Vector3 LastKnownTargetPosition { get; private set; }

        public WorldStateFactory WorldStates => worldStates;
        public HashSet<AgentAction> Actions => actions;
        public HashSet<Goal> Goals => goals;
        public Goal CurrGoal => currGoal;
        public Goal LastGoal => lastGoal;
        public AgentAction CurrAction => currAction;
        public Stack<AgentAction> ActionPlan => actionPlan;

        public AnimatorController animControl => null;

        private WorldStateFactory worldStates;
        private bool isHungry;
        private bool isThirsty;
        private bool isStressed;
        private bool isInDanger;

        private Goal currGoal;
        private Goal lastGoal;
        private AgentAction currAction;
        private bool hasTarget;
        private Vector3 targetPosition;

        private HashSet<Goal> goals;
        private HashSet<AgentAction> actions;
        private ISensor<ITarget> targetSensor;
        private Stack<AgentAction> actionPlan = new Stack<AgentAction>();

        private void Awake()
        {
            SetupSensors();
            SetupWorldStates();
            SetupGoals();
            SetupActions();
        }

        private void Start()
        {
            SimulatorMono.Instance?.RegisterAnimal(this);
        }

        public void SetCurrentGoal(Goal goal, Stack<AgentAction> plan)
        {
            if (currGoal != null && currGoal != goal)
            {
                lastGoal = currGoal;
            }
            currGoal = goal;
            actionPlan = plan;
        }

        public void Tick(float deltaTime)
        {
            UpdateTarget();
            UpdateWorldState();

            UpdateAction(deltaTime);
        }

        private void UpdateAction(float deltaTime)
        {
            if (currAction == null && actionPlan.Count > 0)
            {
                currAction = actionPlan.Pop();
                currAction.Initialize(this);
                currAction.Start();
            }

            if (currAction != null)
            {
                currAction.Update(deltaTime);

                if (currAction.IsCompleted)
                {
                    currAction.Stop();
                    currAction = null;
                }
            }

            if (currGoal != null && currGoal.IsComplete)
            {
                Debug.Log($"Animal {name} has completed its goal: {currGoal.Name}");
                currGoal = null;
            }
        }

        private void UpdateTarget()
        {
            hasTarget = targetSensor.Sense(out ITarget newTarget);
            if (hasTarget)
            {
                Target = newTarget;
                LastKnownTargetPosition = Target.transform.position;
            }
            else
            {
                Target = null;
            }
        }

        private void UpdateWorldState()
        {
            bool prevIsHungry = isHungry;
            bool prevIsThirsty = isThirsty;
            bool prevIsStressed = isStressed;
            bool prevIsInDanger = isInDanger;
            bool prevHasTarget = hasTarget;

            isHungry = worldStates.Get("IsHungry").Evaluate();
            isThirsty = worldStates.Get("IsThirsty").Evaluate();
            isStressed = worldStates.Get("IsStressed").Evaluate();
            isInDanger = worldStates.Get("IsInDanger").Evaluate();
            hasTarget = worldStates.Get("HasTarget").Evaluate();

            HasStatesChanged = (prevIsHungry != isHungry) ||
                               (prevIsThirsty != isThirsty) ||
                               (prevIsStressed != isStressed) ||
                               (prevIsInDanger != isInDanger) ||
                               (prevHasTarget != hasTarget);
        }

        private void SetupSensors()
        {
            targetSensor = new MockSensor<ITarget>(Target, hasTargetDebug);
        }

        private void SetupWorldStates()
        {
            worldStates = new WorldStateFactory();
            worldStates.Add("IsHungry", () => hunger > 0.5f);
            worldStates.Add("IsThirsty", () => thirst > 0.5f);
            worldStates.Add("IsStressed", () => stress > 0.5f);
            worldStates.Add("IsInDanger", () => danger > 0.5f);
            worldStates.Add("HasTarget", () => Target != null);
            worldStates.Add("IsNearTarget", () => Target != null && Vector3.Distance(transform.position, Target.transform.position) < 5f);
        }

        private void SetupGoals()
        {
            goals = new HashSet<Goal>
            {
                new Goal.Builder("GetFood")
                    .AddPrecondition(worldStates.Get("IsHungry"), true)
                    .SetDesiredEffect(worldStates.Get("IsHungry"), false)
                    .SetPriority(1)
                    .Build(),
                new Goal.Builder("GetWater")
                    .AddPrecondition(worldStates.Get("IsThirsty"), true)
                    .SetDesiredEffect(worldStates.Get("IsThirsty"), false)
                    .SetPriority(1)
                    .Build(),
                new Goal.Builder("GetRest")
                    .AddPrecondition(worldStates.Get("IsStressed"), true)
                    .SetDesiredEffect(worldStates.Get("IsStressed"), false)
                    .SetPriority(1)
                    .Build(),
                new Goal.Builder("AvoidDanger")
                    .AddPrecondition(worldStates.Get("IsInDanger"), true)
                    .SetDesiredEffect(worldStates.Get("IsInDanger"), false)
                    .SetPriority(2)
                    .Build(),
            };
        }

        private void SetupActions()
        {
            actions = new HashSet<AgentAction>
            {
                new AgentAction.Builder("EatFood")
                    .WithPrecondition(worldStates.Get("IsNearTarget"), true)
                    .WithPrecondition(worldStates.Get("IsInDanger"), false)
                    .WithPrecondition(worldStates.Get("IsHungry"), true)
                    .WithEffect(worldStates.Get("IsHungry"), false)
                    .WithStrategy(new DebugLogStrategy("Eating food..."))
                    .WithCost(1f)
                    .Build(),

                new AgentAction.Builder("Flee")
                    .WithPrecondition(worldStates.Get("IsInDanger"), true)
                    .WithEffect(worldStates.Get("IsInDanger"), false)
                    .WithStrategy(new DebugLogStrategy("Fleeing from predator..."))
                    .WithCost(2f)
                    .Build(),

                new AgentAction.Builder("ApproachTarget")
                    .WithPrecondition(worldStates.Get("HasTarget"), true)
                    .WithEffect(worldStates.Get("IsNearTarget"), true)
                    .WithStrategy(new DebugLogStrategy("Approaching target..."))
                    .WithCost(1f)
                    .Build(),

                new AgentAction.Builder("DrinkWater")
                    .WithPrecondition(worldStates.Get("IsThirsty"), true)
                    .WithPrecondition(worldStates.Get("IsNearTarget"), true)
                    .WithEffect(worldStates.Get("IsThirsty"), false)
                    .WithStrategy(new DebugLogStrategy("Drinking water..."))
                    .WithCost(1f)
                    .Build(),

                new AgentAction.Builder("Rest")
                    .WithPrecondition(worldStates.Get("IsStressed"), true)
                    .WithPrecondition(worldStates.Get("IsInDanger"), false)
                    .WithEffect(worldStates.Get("IsStressed"), false)
                    .WithStrategy(new DebugLogStrategy("Resting..."))
                    .WithCost(1f)
                    .Build(),

                new AgentAction.Builder("SearchForTarget")
                    .WithPrecondition(worldStates.Get("HasTarget"), false)
                    .WithEffect(worldStates.Get("HasTarget"), true)
                    .WithStrategy(new DebugLogStrategy("Searching for target..."))
                    .WithCost(1f)
                    .Build(),
            };
        }
    }
}