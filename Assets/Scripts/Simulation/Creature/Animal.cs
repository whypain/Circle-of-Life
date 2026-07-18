using UnityEngine;
using Simulation.GOAP;
using System.Collections.Generic;

namespace Simulation.Creature
{
    public class Animal : MonoBehaviour
    {
        public int FoodQuantity = 0;
        private WorldStateFactory worldStates;

        private Goal currGoal;
        private AgentAction currAction;

        private HashSet<Goal> goals;
        private HashSet<AgentAction> actions;
        private Dictionary<string, ISensor> sensors;

        private void Start()
        {
            SetupSensors();
            SetupWorldStates();
            SetupGoals();
            SetupActions();
        }

        private void SetupSensors()
        {
            sensors = new Dictionary<string, ISensor>
            {
                { "SeesPrey", new MockSensor(true) },
                { "SeesPredator", new MockSensor(false) },
            };
        }

        private void SetupWorldStates()
        {
            worldStates = new WorldStateFactory();
            worldStates.Add("NearFood", () => Vector3.Distance(transform.position, Vector3.zero) < 5f);
            worldStates.Add("IsFull", () => FoodQuantity > 10);
            worldStates.Add("IsHungry", () => FoodQuantity <= 5);
            worldStates.Add("SeesPrey", () => sensors["SeesPrey"].Sense());
            worldStates.Add("SeesPredator", () => sensors["SeesPredator"].Sense());
            worldStates.Add("IsSafe", () => !sensors["SeesPredator"].Sense());
        }

        private void SetupGoals()
        {
            goals = new HashSet<Goal>
            {
                new Goal.Builder("GetFed")
                    .AddPrecondition(worldStates.Get("IsHungry")) 
                    .SetDesiredEffect(worldStates.Get("IsFull"))
                    .Build(),
            };
        }

        private void SetupActions()
        {
            actions = new HashSet<AgentAction>
            {
                new AgentAction.Builder("EatFood")
                    .AddPrecondition(worldStates.Get("NearFood")) 
                    .AddPrecondition(worldStates.Get("IsSafe"))
                    .AddEffects(worldStates.Get("IsFull")) 
                    .Build(),
                
                new AgentAction.Builder("Flee")
                    .AddPrecondition(worldStates.Get("SeesPredator"))
                    .AddEffects(worldStates.Get("IsSafe")) 
                    .Build()
            };
        }
    }
}