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

            // prefer new action and goals to prevent repetitive behavior
            if (agent.LastGoal != null) { agent.LastGoal.Priority -= 0.01f; }
            if (agent.LastAction != null) { agent.LastAction.Cost += 0.01f; }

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
                Queue<AgentAction> actionPlan = new Queue<AgentAction>();
                actionPlan = Plan(potentialGoal.DesiredEffect, agent.Actions);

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

        private Queue<AgentAction> Plan(Condition desiredEffect, HashSet<AgentAction> availableActions)
        {
            ActionNode node = PlanRecursive(null, desiredEffect, availableActions);
            var actionPlan = new Queue<AgentAction>();

            while (node != null)
            {
                actionPlan.Enqueue(node.Action);
                node = node.Parent;
            }

            return actionPlan;
        }

        private ActionNode PlanRecursive(ActionNode parentNode, Condition missingCondition, HashSet<AgentAction> availableActions)
        {
            Debug.Log($"Finding action for desired effect: {missingCondition.Name} = {missingCondition.Expected}");

            HashSet<AgentAction> actions = GetActionSatisfying(missingCondition, availableActions);
            foreach (var action in actions)
            {
                ActionNode newNode = new ActionNode(action, parentNode);
                if (action.CanPerform)
                {
                    Debug.Log($"Action {action.Name} can be performed to satisfy {missingCondition.Name}");
                    return newNode;
                }
                else
                {
                    var unmetConditions = action.Precondition.Values.Where(p => !p.IsSatisfied).ToList();
                    foreach (var condition in unmetConditions)
                    {
                        ActionNode completedNode = PlanRecursive(newNode, condition, availableActions);

                        return completedNode;
                    }
                }
            }

            return null;
        }

        private HashSet<AgentAction> GetActionSatisfying(Condition desiredEffect, HashSet<AgentAction> availableActions)
        {
            return availableActions
                .Where(a => desiredEffect.Equals(a.Effect))
                .OrderBy(a => GetHeuristicCost(a))
                .ToHashSet();
        }

        private float GetHeuristicCost(AgentAction action)
        {
            float cost = action.Cost;
            if (action.Precondition != null)
            {
                cost += action.Precondition.Count(p => !p.Value.IsSatisfied);
            }
            return cost;
        }
    }
}