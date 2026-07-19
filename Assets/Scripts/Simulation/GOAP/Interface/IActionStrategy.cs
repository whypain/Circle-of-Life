namespace Simulation.GOAP
{
    public interface IActionStrategy
    {
        void Initialize(IAgent agent);
        void Start();
        void Update(float deltaTime);
        void Stop();
        bool IsComplete();
    }
}