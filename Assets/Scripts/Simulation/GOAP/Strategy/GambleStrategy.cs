using UnityEngine;

namespace Simulation.GOAP
{
    public class GambleStrategy : IActionStrategy
    {
        private float elapsedTime = 0f;

        public void Initialize(IAgent agent) { }

        public void Start()
        {
            elapsedTime = 0f;
        }

        public void Update(float deltaTime)
        {
            elapsedTime += deltaTime;
        }

        public void Stop() { }

        public bool IsComplete()
        {
            return elapsedTime >= 3f && Random.value > 0.5f;
        }
    }
}