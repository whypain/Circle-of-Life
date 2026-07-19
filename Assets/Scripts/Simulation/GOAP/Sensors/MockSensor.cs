namespace Simulation.GOAP
{
    public class MockSensor<TOut> : ISensor<TOut>
    {
        private bool returnValue;
        private TOut data;

        public MockSensor(TOut data, bool returnValue)
        {
            this.data = data;
            this.returnValue = returnValue;
        }

        public bool Sense(out TOut data)
        {
            data = this.data;
            return returnValue;
        }
    }
}