using Xunit;

namespace TDDMicroExercises.TirePressureMonitoringSystem
{
    public class AlarmTest
    {
        private class MockSensor : ISensor
        {
            private readonly double _pressureValue;

            public MockSensor(double pressureValue)
            {
                _pressureValue = pressureValue;
            }

            public double PopNextPressurePsiValue()
            {
                return _pressureValue;
            }
        }

        [Fact]
        public void Foo()
        {
            Alarm alarm = new Alarm();
            Assert.False(alarm.AlarmOn);
        }
    }
}