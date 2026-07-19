using UnityEngine;
using Simulation.GOAP;

namespace Simulation.Creature
{
    public class SimulatorMono : MonoBehaviour
    {
        public static SimulatorMono Instance { get; private set; }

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

        public void RegisterAnimal(IAgent agent)
        {
            simulator.RegisterAgent(agent);
        }

        private void FixedUpdate()
        {
            simulator.Update();
        }
    }
}