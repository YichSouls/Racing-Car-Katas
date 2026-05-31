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
        public void AlarmIsOffByDefault()
        {
            Alarm alarm = new Alarm(new MockSensor(20));
            Assert.False(alarm.AlarmOn);
        }

        [Fact]
        public void AlarmTurnsOnWhenPressureIsTooLow()
        {
            Alarm alarm = new Alarm(new MockSensor(16));
            alarm.Check();
            Assert.True(alarm.AlarmOn);
        }

        [Fact]
        public void AlarmTurnsOnWhenPressureIsTooHigh()
        {
            Alarm alarm = new Alarm(new MockSensor(22));
            alarm.Check();
            Assert.True(alarm.AlarmOn);
        }
    }
}