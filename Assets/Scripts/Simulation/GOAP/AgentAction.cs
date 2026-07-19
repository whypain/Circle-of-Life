using System;

namespace Simulation.GOAP
{
    public class AgentAction
    {
        public string Name { get; private set; }
        public bool CanPerform => precondition == null || precondition.Invoke();
        public bool IsCompleted => effect == null || effect.Invoke();

        private Func<bool> precondition;
        private Func<bool> effect;
        private IActionStrategy strategy;

        public AgentAction(Func<bool> precondition, Func<bool> effect)
        {
            this.precondition = precondition;
            this.effect = effect;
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
                action = new AgentAction(null, null);
                action.Name = name;
            }

            public Builder WithPrecondition(WorldState state, bool expected)
            {
                action.precondition += () => state.Evaluate() == expected;
                return this;
            }

            public Builder WithEffect(WorldState state, bool expected)
            {
                action.effect += () => state.Evaluate() == expected;
                return this;
            }

            public Builder WithStrategy(IActionStrategy strategy)
            {
                action.strategy = strategy;
                return this;
            }

            public AgentAction Build()
            {
                return action;
            }
        }
    }
}