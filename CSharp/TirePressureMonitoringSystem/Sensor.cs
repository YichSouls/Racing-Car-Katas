using System;

namespace TDDMicroExercises.TirePressureMonitoringSystem
{
    public interface ISensor
    {
        double PopNextPressurePsiValue();
    }

    public class Sensor : ISensor
    {
        private const double offset = 16;
        private readonly Random _random;

        public Sensor(Random random)
        {
            _random = random;
        }

        public double PopNextPressurePsiValue()
        {
            double pressureTelemetryValue = SamplePressure();

            return offset + pressureTelemetryValue;
        }

        private double SamplePressure()
        {
            // placeholder implementation that simulate a real sensor in a real tire
            double pressureTelemetryValue = 6 * _random.NextDouble() * _random.NextDouble();
            return pressureTelemetryValue;
        }
    }
}
