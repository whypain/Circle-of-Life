using System;
using System.Collections.Generic;

namespace Simulation.GOAP
{
    public class WorldState
    {
        public string Name { get; private set; }
        public Func<bool> Evaluate;

        public WorldState(string name, Func<bool> evaluate)
        {
            Name = name;
            Evaluate = evaluate;
        }

        public override bool Equals(object obj)
        {
            if (obj is WorldState other)
            {
                return Name == other.Name;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return Name.GetHashCode();
        }
    }

    public class WorldStateFactory
    {
        private readonly Dictionary<string, WorldState> worldStates = new Dictionary<string, WorldState>();

        public void Add(string name, Func<bool> evaluate)
        {
            var state = new WorldState(name, evaluate);
            worldStates[name] = state;
        }

        public WorldState Get(string name)
        {
            if (worldStates.TryGetValue(name, out var state))
            {
                return state;
            }
            throw new KeyNotFoundException($"WorldState with name '{name}' not found.");
        }

        public List<WorldState> AllStates => new List<WorldState>(worldStates.Values);
    }
}