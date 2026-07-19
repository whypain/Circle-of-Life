using System;
using System.Collections.Generic;
using System.Linq;

namespace Simulation.GOAP
{
    public class Goal
    {
        public string Name { get; private set; }
        public Func<bool> Preconditions { get; private set; }
        public Func<bool> DesiredEffect { get; private set; }

        public bool IsComplete => DesiredEffect.Invoke();
        public bool CanAchieve => Preconditions == null || Preconditions.Invoke();


        public Goal(Func<bool> preconditions, Func<bool> desiredEffect)
        {
            Preconditions = preconditions;
            DesiredEffect = desiredEffect;
        }

        public class Builder
        {
            readonly Goal goal;

            public Builder(string name)
            {
                goal = new Goal(null, null);
                goal.Name = name;
            }

            public Builder AddPrecondition(Func<bool> condition)
            {
                goal.Preconditions = condition;
                return this;
            }

            public Builder SetDesiredEffect(Func<bool> effect)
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