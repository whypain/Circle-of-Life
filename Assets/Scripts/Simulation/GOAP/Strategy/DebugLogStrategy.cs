using UnityEngine;

namespace Simulation.GOAP
{
    public class DebugLogStrategy : IActionStrategy
    {
        private string message;

        public DebugLogStrategy(string message)
        {
            this.message = message;
        }

        public void Initialize(IAgent agent) { }

        public void Start()
        {
            Debug.Log(message);
        }

        public void Update(float deltaTime) { }

        public void Stop() { }
    }
}