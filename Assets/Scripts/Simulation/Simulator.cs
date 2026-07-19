using UnityEngine;
using Simulation.GOAP;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Simulation.Creature
{
    public class Simulator
    {
        private List<IAgent> agents = new List<IAgent>();
        private Queue<IAgent> agentsNeedingPlanning = new Queue<IAgent>();

        public void RegisterAgent(IAgent agent)
        {
            if (!agents.Contains(agent))
            {
                agents.Add(agent);
            }
        }

        public void Update()
        {
            agentsNeedingPlanning.Clear();

            foreach (var agent in agents)
            {
                agent.Tick(Time.fixedDeltaTime);
                if (agent.HasStatesChanged || agent.CurrGoal == null || agent.CurrGoal.IsComplete) 
                {
                    agentsNeedingPlanning.Enqueue(agent);
                }
            }

            PlanActionForAnimalsNeedingPlanning();
        }
        private void PlanActionForAnimalsNeedingPlanning()
        {
            while (agentsNeedingPlanning.Count > 0)
            {
                var agent = agentsNeedingPlanning.Dequeue();
                PlanActionForAgent(agent);
            }
        }

        private void PlanActionForAgent(IAgent agent)
        {
            HashSet<Goal> achievableGoals = agent.Goals;
            if (agent.LastGoal != null)
            {
                var lastGoal = achievableGoals.FirstOrDefault(g => g == agent.LastGoal);
                lastGoal.Priority -= 0.1f;
            }

            achievableGoals = achievableGoals
                .Where(g => g.CanAchieve && !g.IsComplete)
                .OrderByDescending(g => g.Priority)
                .ToHashSet();
            
            if (achievableGoals.Count == 0)
            {
                Debug.Log($"No achievable goals for Agent {agent.GetType().Name}");
                return;
            }

            foreach (var potentialGoal in achievableGoals)
            {
                Stack<AgentAction> actionPlan = new Stack<AgentAction>();
                actionPlan = FindAction(potentialGoal.DesiredEffect, agent.Actions, ref actionPlan);

                if (actionPlan.Count > 0)
                {
                    agent.SetCurrentGoal(potentialGoal, actionPlan);
                    Debug.Log($"Animal {agent.GetType().Name} has a new goal: {potentialGoal.Name} with action plan: {string.Join(", ", actionPlan.Select(a => a.Name))}");
                    return;
                }
            }

            Debug.Log($"Agent {agent.GetType().Name} can't plan any actions for its goals.");
            Debug.Break();

        }

        private Stack<AgentAction> FindAction(Belief desiredEffect, HashSet<AgentAction> availableActions, ref Stack<AgentAction> actionPlan)
        {
            HashSet<AgentAction> validActions = new HashSet<AgentAction>();
            Debug.Log($"Finding action for desired effect: {desiredEffect.Name}");
            foreach (var action in availableActions)
            {
                Debug.Log($"Checking action: {action.Name} | {(desiredEffect.Equals(action.Effect) ? "valid" : "invalid")} | CanPerform: {action.CanPerform}");
                if (desiredEffect.Equals(action.Effect))
                {
                    validActions.Add(action);
                }
            }

            validActions = validActions.OrderBy(a => a.Cost).ToHashSet();
            foreach (var action in validActions)
            {
                if (action.CanPerform)
                {
                    actionPlan.Push(action);
                }
                else
                {
                    var missingPreconditions = action.Precondition
                        .Where(p => !p.Value.IsSatisfied)
                        .ToDictionary(p => p.Key, p => p.Value);

                    foreach (var missingPrecondition in missingPreconditions)
                    {
                        actionPlan.Push(action);
                        FindAction(missingPrecondition.Value, availableActions, ref actionPlan);
                    }
                }
            }

            return actionPlan;
        }
    }
}