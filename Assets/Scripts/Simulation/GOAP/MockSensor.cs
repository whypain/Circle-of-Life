namespace Simulation.GOAP
{
    public class MockSensor : ISensor
    {
        private bool returnValue;

        public MockSensor(bool returnValue = true)
        {
            this.returnValue = returnValue;
        }

        public bool Sense()
        {
            return returnValue;
        }
    }
}