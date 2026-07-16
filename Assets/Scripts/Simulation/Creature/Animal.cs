using UnityEngine;
using Simulation.GOAP;

namespace Simulation.Creature
{
    public class Animal : MonoBehaviour
    {
        public int FoodQuantity = 0;
        private WorldStateFactory worldStates;
        private ActionFactory agentActions;

        private Goal currGoal;
        private AgentAction currAction;

        private void Start()
        {
            SetupWorldStates();
            SetupGoals();
            SetupActions();
        }

        private void SetupWorldStates()
        {
            worldStates = new WorldStateFactory();
            worldStates.Add("NearFood", () => Vector3.Distance(transform.position, Vector3.zero) < 5f);
            worldStates.Add("IsFull", () => FoodQuantity > 10);
            worldStates.Add("IsHungry", () => FoodQuantity <= 5);
        }

        private void SetupGoals()
        {
            Goal getFed = new Goal.Builder("GetFed")
                .AddPrecondition(worldStates.Get("IsHungry")) // Must be hungry
                .SetDesiredEffect(worldStates.Get("IsFull")) // Desired effect is to be full
                .Build();
        }

        private void SetupActions()
        {
            // Example action: EatFood
            agentActions = new ActionFactory();
            agentActions.Add(new AgentAction.Builder("EatFood")
                .AddPrecondition(worldStates.Get("NearFood"))
                .AddEffects(worldStates.Get("IsFull"))
                .Build());
        }
    }
}