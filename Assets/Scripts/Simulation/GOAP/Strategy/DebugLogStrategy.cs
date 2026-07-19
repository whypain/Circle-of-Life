using UnityEngine;

namespace Simulation.GOAP
{
    public class DebugLogStrategy : IActionStrategy
    {
        private string message;
        private float elapsedTime = 0f;


        public DebugLogStrategy(string message)
        {
            this.message = message;
        }

        public void Initialize(IAgent agent) { }

        public void Start()
        {
            Debug.Log(message);
            elapsedTime = 0f;
        }

        public void Update(float deltaTime)
        {
            elapsedTime += deltaTime;
        }

        public void Stop() { }

        public bool IsComplete()
        {
            return elapsedTime >= 5f;
        }
    }
}