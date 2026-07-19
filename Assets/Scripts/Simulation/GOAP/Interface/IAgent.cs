using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;

namespace Simulation.GOAP
{
    public interface IAgent
    {
        bool HasStatesChanged { get; }
        Transform transform { get; }
        AnimatorController animControl { get; }

        Goal CurrGoal { get; }
        Goal LastGoal { get; }
        HashSet<Goal> Goals { get; }
        HashSet<AgentAction> Actions { get; }
        Queue<AgentAction> ActionPlan { get; }
        AgentAction CurrAction { get; }
        AgentAction LastAction { get; }

        void Tick(float deltaTime);
        void SetCurrentGoal(Goal goal, Queue<AgentAction> plan);
    }
}