using UnityEngine;
using Simulation.GOAP;

namespace Simulation.Creature
{
    public class SimulatorMono : MonoBehaviour
    {
        [SerializeField] private Transform agentsParent;
        [SerializeField] private int agentsToSpawn = 1000;

        public static SimulatorMono Instance { get; private set; }

        private double updateTime;
        private double finishUpdateTime;
        public double UpdateDurationMS => (finishUpdateTime - updateTime) * 1000.0; // Convert to milliseconds

        private Simulator simulator = new Simulator();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this.gameObject);
            }
            else
            {
                Instance = this;
            }
        }

        private void Start()
        {
            for (int i = 0; i < agentsToSpawn; i++)
            {
                var agentGO = new GameObject($"Agent_{i}");
                agentGO.transform.SetParent(agentsParent);
                var agent = agentGO.AddComponent<Animal>();
                RegisterAnimal(agent);
            }
        }

        public void RegisterAnimal(IAgent agent)
        {
            simulator.RegisterAgent(agent);
        }

        private void FixedUpdate()
        {
            updateTime = Time.realtimeSinceStartupAsDouble;

            simulator.Update();

            finishUpdateTime = Time.realtimeSinceStartupAsDouble;
        }
    }
}