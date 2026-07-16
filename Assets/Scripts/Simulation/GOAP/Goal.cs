using System;
using System.Collections.Generic;
using System.Linq;

namespace Simulation.GOAP
{
    public class Goal
    {
        public string Name { get; private set; }
        public HashSet<WorldState> Preconditions { get; }
        public WorldState DesiredEffect { get; private set; }

        public bool IsComplete() => DesiredEffect.Evaluate();
        public bool IsValid() => Preconditions.All(state => state.Evaluate());
        public Goal(HashSet<WorldState> preconditions, WorldState desiredEffect)
        {
            Preconditions = preconditions;
            DesiredEffect = desiredEffect;
        }

        public class Builder
        {
            readonly Goal goal;

            public Builder(string name)
            {
                goal = new Goal(new HashSet<WorldState>(), null);
                goal.Name = name;
            }

            public Builder AddPrecondition(WorldState state)
            {
                goal.Preconditions.Add(state);
                return this;
            }

            public Builder SetDesiredEffect(WorldState effect)
            {
                goal.DesiredEffect = effect;
                return this;
            }

            public Goal Build()
            {
                return goal;
            }
        }
    }
}