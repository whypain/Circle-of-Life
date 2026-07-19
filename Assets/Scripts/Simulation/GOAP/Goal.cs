using System.Collections.Generic;
using System.Linq;

namespace Simulation.GOAP
{
    public class Goal
    {
        public string Name { get; private set; }
        public float Priority { get; set; } = 0;
        public Dictionary<string, Condition> Preconditions { get; private set; }
        public Condition DesiredEffect { get; private set; }
        public bool Expected { get; private set; }

        public bool IsComplete => DesiredEffect == null || DesiredEffect.IsSatisfied;
        public bool CanAchieve => Preconditions == null || Preconditions.Values.All(p => p.IsSatisfied);

        public Goal()
        {
            Preconditions = null;
            DesiredEffect = null;
        }

        public class Builder
        {
            readonly Goal goal;

            public Builder(string name)
            {
                goal = new Goal();
                goal.Name = name;
            }

            public Builder AddPrecondition(WorldState state, bool expected)
            {
                goal.Preconditions ??= new Dictionary<string, Condition>();
                goal.Preconditions.TryAdd(state.Name, new Condition(state, expected));
                return this;
            }

            public Builder SetDesiredEffect(WorldState effect, bool expected)
            {
                goal.DesiredEffect = new Condition(effect, expected);
                return this;
            }

            public Builder SetPriority(float priority)
            {
                goal.Priority = priority;
                return this;
            }

            public Goal Build()
            {
                return goal;
            }
        }
    }
}