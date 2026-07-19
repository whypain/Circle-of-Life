namespace Simulation.GOAP
{
    public interface ISensor<TData>
    {
        public abstract bool Sense(out TData data);
    }
}