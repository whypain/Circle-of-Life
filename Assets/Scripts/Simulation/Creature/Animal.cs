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

        public WorldStateFactory WorldStates { get; private set; }
        public HashSet<AgentAction> Actions { get; private set; }
        public HashSet<Goal> Goals { get; private set; }
        public Goal CurrGoal { get; private set; }
        public Goal LastGoal { get; private set; }
        public AgentAction CurrAction { get; private set; }
        public AgentAction LastAction { get; private set; }
        public Queue<AgentAction> ActionPlan { get; private set; } = new Queue<AgentAction>();

        public AnimatorController animControl => null;

        private bool isHungry;
        private bool isThirsty;
        private bool isStressed;
        private bool isInDanger;
        private bool hasTarget;

        private ISensor<ITarget> targetSensor;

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

        public void SetCurrentGoal(Goal goal, Queue<AgentAction> plan)
        {
            if (CurrGoal != null && CurrGoal != goal)
            {
                LastGoal = CurrGoal;
            }
            CurrGoal = goal;
            ActionPlan = plan;

            // force reset current action
            LastAction = CurrAction;
            CurrAction = null;
        }

        public void Tick(float deltaTime)
        {
            UpdateStats(deltaTime);
            UpdateTarget();
            UpdateWorldState();

            UpdateAction(deltaTime);
        }

        private void UpdateStats(float deltaTime)
        {
            hunger = Mathf.Clamp01(hunger + 0.01f * deltaTime);
            thirst = Mathf.Clamp01(thirst + 0.015f * deltaTime);
            stress = Mathf.Clamp01(stress + 0.005f * deltaTime);
            danger = Mathf.Clamp01(danger + 0.02f * deltaTime);

            Hunger = hunger;
            Thirst = thirst;
            Stress = stress;
            Danger = danger;
        }

        private void UpdateAction(float deltaTime)
        {
            if (CurrAction == null && ActionPlan.Count > 0)
            {
                CurrAction = ActionPlan.Dequeue();
                CurrAction.Initialize(this);
                CurrAction.Start();
            }

            if (CurrAction != null)
            {
                CurrAction.Update(deltaTime);

                if (CurrAction.IsCompleted)
                {
                    LastAction = CurrAction;
                    CurrAction.Stop();
                    CurrAction = null;
                    HasStatesChanged = true; // Mark state change to trigger re-planning
                }
            }

            if (CurrGoal != null && CurrGoal.IsComplete)
            {
                CurrGoal = null;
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

            isHungry = WorldStates.Get("IsHungry").Evaluate();
            isThirsty = WorldStates.Get("IsThirsty").Evaluate();
            isStressed = WorldStates.Get("IsStressed").Evaluate();
            isInDanger = WorldStates.Get("IsInDanger").Evaluate();
            hasTarget = WorldStates.Get("HasTarget").Evaluate();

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
            WorldStates = new WorldStateFactory();
            WorldStates.Add("Nothing", () => true);
            WorldStates.Add("IsHungry", () => hunger > 0.5f);
            WorldStates.Add("IsThirsty", () => thirst > 0.5f);
            WorldStates.Add("IsStressed", () => stress > 0.5f);
            WorldStates.Add("IsInDanger", () => danger > 0.5f);
            WorldStates.Add("HasTarget", () => Target != null);
            WorldStates.Add("IsNearTarget", () => Target != null && Vector3.Distance(transform.position, Target.transform.position) < 5f);
        }

        private void SetupGoals()
        {
            Goals = new HashSet<Goal>
            {
                new Goal.Builder("Chill")
                    .AddPrecondition(WorldStates.Get("Nothing"), true)
                    .SetDesiredEffect(WorldStates.Get("Nothing"), false)
                    .SetPriority(0.5f)
                    .Build(),
                new Goal.Builder("GetFood")
                    .AddPrecondition(WorldStates.Get("IsHungry"), true)
                    .SetDesiredEffect(WorldStates.Get("IsHungry"), false)
                    .SetPriority(1)
                    .Build(),
                new Goal.Builder("GetWater")
                    .AddPrecondition(WorldStates.Get("IsThirsty"), true)
                    .SetDesiredEffect(WorldStates.Get("IsThirsty"), false)
                    .SetPriority(1)
                    .Build(),
                new Goal.Builder("GetRest")
                    .AddPrecondition(WorldStates.Get("IsStressed"), true)
                    .SetDesiredEffect(WorldStates.Get("IsStressed"), false)
                    .SetPriority(1)
                    .Build(),
                new Goal.Builder("AvoidDanger")
                    .AddPrecondition(WorldStates.Get("IsInDanger"), true)
                    .SetDesiredEffect(WorldStates.Get("IsInDanger"), false)
                    .SetPriority(2)
                    .Build(),
            };
        }

        private void SetupActions()
        {
            Actions = new HashSet<AgentAction>
            {
                new AgentAction.Builder("EatFood")
                    .WithPrecondition(WorldStates.Get("IsNearTarget"), true)
                    .WithPrecondition(WorldStates.Get("IsInDanger"), false)
                    .WithPrecondition(WorldStates.Get("IsHungry"), true)
                    .WithEffect(WorldStates.Get("IsHungry"), false)
                    .WithStrategy(new GambleStrategy())
                    .WithCost(1f)
                    .Build(),

                new AgentAction.Builder("Flee")
                    .WithPrecondition(WorldStates.Get("IsInDanger"), true)
                    .WithEffect(WorldStates.Get("IsInDanger"), false)
                    .WithStrategy(new GambleStrategy())
                    .WithCost(2f)
                    .Build(),

                new AgentAction.Builder("ApproachTarget")
                    .WithPrecondition(WorldStates.Get("HasTarget"), true)
                    .WithEffect(WorldStates.Get("IsNearTarget"), true)
                    .WithStrategy(new GambleStrategy())
                    .WithCost(1f)
                    .Build(),

                new AgentAction.Builder("DrinkWater")
                    .WithPrecondition(WorldStates.Get("IsThirsty"), true)
                    .WithPrecondition(WorldStates.Get("IsNearTarget"), true)
                    .WithEffect(WorldStates.Get("IsThirsty"), false)
                    .WithStrategy(new GambleStrategy())
                    .WithCost(1f)
                    .Build(),

                new AgentAction.Builder("Rest")
                    .WithPrecondition(WorldStates.Get("IsStressed"), true)
                    .WithPrecondition(WorldStates.Get("IsInDanger"), false)
                    .WithEffect(WorldStates.Get("IsStressed"), false)
                    .WithStrategy(new GambleStrategy())
                    .WithCost(1f)
                    .Build(),

                new AgentAction.Builder("SearchForTarget")
                    .WithPrecondition(WorldStates.Get("HasTarget"), false)
                    .WithEffect(WorldStates.Get("HasTarget"), true)
                    .WithStrategy(new GambleStrategy())
                    .WithCost(1f)
                    .Build(),

                new AgentAction.Builder("Wander")
                    .WithPrecondition(WorldStates.Get("IsInDanger"), false)
                    .WithEffect(WorldStates.Get("Nothing"), false)
                    .WithStrategy(new GambleStrategy())
                    .WithCost(0.5f)
                    .Build(),

                new AgentAction.Builder("LookAround")
                    .WithEffect(WorldStates.Get("Nothing"), false)
                    .WithStrategy(new GambleStrategy())
                    .WithCost(0.5f)
                    .Build(),
            };
        }
    }
}