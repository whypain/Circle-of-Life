using System;
using System.Collections.Generic;
using System.Linq;

namespace Simulation.GOAP
{
    public class Condition
    {
        public string Name;
        public WorldState State { get; private set; }
        public bool Expected { get; private set; }
        public bool IsSatisfied => State.Evaluate() == Expected;

        public Condition(WorldState state, bool expected)
        {
            State = state;
            Expected = expected;
            Name = state.Name;
        }

        public override bool Equals(object obj)
        {
            if (obj is Condition other)
            {
                return State.Equals(other.State) && Expected == other.Expected;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(State, Expected);
        }
    }

    public class ActionNode
    {
        public AgentAction Action { get; private set; }
        public ActionNode Parent { get; private set; }

        public ActionNode(AgentAction action, ActionNode parent)
        {
            Action = action;
            Parent = parent;
        }
    }

    public class AgentAction
    {
        public string Name { get; private set; }
        public Dictionary<string, Condition> Precondition { get; private set; }
        public Condition Effect { get; private set; }
        public float Cost;
        public bool CanPerform => Precondition == null || Precondition.Values.All(p => p.IsSatisfied);
        public bool IsCompleted => Effect == null || Effect.IsSatisfied || strategy.IsComplete();

        private IActionStrategy strategy;

        public AgentAction()
        {
            this.Precondition = null;
            this.Effect = null;
        }

        public void Initialize(IAgent agent) => strategy?.Initialize(agent); 
        public void Start() => strategy?.Start();
        public void Update(float deltaTime) => strategy?.Update(deltaTime);
        public void Stop() => strategy?.Stop();

        public class Builder
        {
            readonly AgentAction action;

            public Builder(string name)
            {
                action = new AgentAction();
                action.Name = name;
            }

            public Builder WithPrecondition(WorldState state, bool expected)
            {
                action.Precondition ??= new Dictionary<string, Condition>();
                action.Precondition.TryAdd(state.Name, new Condition(state, expected));
                return this;
            }

            public Builder WithEffect(WorldState state, bool expected)
            {
                action.Effect = new Condition(state, expected);
                return this;
            }

            public Builder WithStrategy(IActionStrategy strategy)
            {
                action.strategy = strategy;
                return this;
            }

            public Builder WithCost(float cost)
            {
                action.Cost = cost;
                return this;
            }

            public AgentAction Build()
            {
                return action;
            }
        }
    }
}