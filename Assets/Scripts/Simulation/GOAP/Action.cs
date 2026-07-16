using System.Collections.Generic;
using System.Linq;

namespace Simulation.GOAP
{
    public class AgentAction
    {
        public string Name { get; private set; }
        public HashSet<WorldState> Preconditions { get; }
        public HashSet<WorldState> Effects { get; private set; }

        public bool IsComplete() => Effects.All(state => state.Evaluate());
        public bool IsValid() => Preconditions.All(state => state.Evaluate());

        public AgentAction(HashSet<WorldState> preconditions, HashSet<WorldState> effects)
        {
            Preconditions = preconditions;
            Effects = effects;
        }

        public class Builder
        {
            readonly AgentAction action;

            public Builder(string name)
            {
                action = new AgentAction(new HashSet<WorldState>(), null);
                action.Name = name;
            }

            public Builder AddPrecondition(WorldState state)
            {
                action.Preconditions.Add(state);
                return this;
            }

            public Builder AddEffects(WorldState effect)
            {
                action.Effects.Add(effect);
                return this;
            }

            public AgentAction Build()
            {
                return action;
            }
        }
    }

    public class ActionFactory
    {
        private readonly Dictionary<string, AgentAction> actions = new Dictionary<string, AgentAction>();

        public void Add(AgentAction action)
        {
            actions[action.Name] = action;
        }

        public AgentAction Get(string name)
        {
            if (actions.TryGetValue(name, out var action))
            {
                return action;
            }
            throw new KeyNotFoundException($"AgentAction with name '{name}' not found.");
        }
    }
}