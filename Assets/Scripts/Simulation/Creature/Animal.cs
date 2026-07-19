using UnityEngine;
using Simulation.GOAP;
using System.Collections.Generic;

namespace Simulation.Creature
{
    public class Animal : MonoBehaviour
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
        public ITarget Target { get; private set; }
        public Vector3 LastKnownTargetPosition { get; private set; }
        public WorldStateFactory WorldStates => worldStates;

        private WorldStateFactory worldStates;

        private Goal currGoal;
        private AgentAction currAction;
        private bool hasTarget;
        private Vector3 targetPosition;

        private HashSet<Goal> goals;
        private HashSet<AgentAction> actions;
        private ISensor<ITarget> targetSensor;

        private void Awake()
        {
            SetupSensors();
            SetupWorldStates();
            SetupGoals();
            SetupActions();
        }

        private void FixedUpdate()
        {
            UpdateTarget();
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
                    .AddPrecondition(null) 
                    .SetDesiredEffect(() => worldStates.Get("IsHungry").Evaluate() == false)
                    .Build(),
                new Goal.Builder("GetWater")
                    .AddPrecondition(null) 
                    .SetDesiredEffect(() => worldStates.Get("IsThirsty").Evaluate() == false)
                    .Build(),
                new Goal.Builder("GetRest")
                    .AddPrecondition(null) 
                    .SetDesiredEffect(() => worldStates.Get("IsStressed").Evaluate() == false)
                    .Build(),
                new Goal.Builder("AvoidDanger")
                    .AddPrecondition(null) 
                    .SetDesiredEffect(() => worldStates.Get("IsInDanger").Evaluate() == false)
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
                    .Build(),

                new AgentAction.Builder("Flee")
                    .WithPrecondition(worldStates.Get("IsInDanger"), true)
                    .WithEffect(worldStates.Get("IsInDanger"), false)
                    .WithStrategy(new DebugLogStrategy("Fleeing from predator..."))
                    .Build(),

                new AgentAction.Builder("ApproachTarget")
                    .WithPrecondition(worldStates.Get("HasTarget"), true)
                    .WithEffect(worldStates.Get("IsNearTarget"), true)
                    .WithStrategy(new DebugLogStrategy("Approaching target..."))
                    .Build(),

                new AgentAction.Builder("DrinkWater")
                    .WithPrecondition(worldStates.Get("IsThirsty"), true)
                    .WithPrecondition(worldStates.Get("IsNearTarget"), true)
                    .WithEffect(worldStates.Get("IsThirsty"), false)
                    .WithStrategy(new DebugLogStrategy("Drinking water..."))
                    .Build(),

                new AgentAction.Builder("Rest")
                    .WithPrecondition(worldStates.Get("IsStressed"), true)
                    .WithPrecondition(worldStates.Get("IsInDanger"), false)
                    .WithEffect(worldStates.Get("IsStressed"), false)
                    .WithStrategy(new DebugLogStrategy("Resting..."))
                    .Build(),

                new AgentAction.Builder("SearchForTarget")
                    .WithPrecondition(worldStates.Get("HasTarget"), false)
                    .WithEffect(worldStates.Get("HasTarget"), true)
                    .WithStrategy(new DebugLogStrategy("Searching for target..."))
                    .Build(),
            };
        }
    }
}