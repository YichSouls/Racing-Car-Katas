using Xunit;

namespace TDDMicroExercises.TelemetrySystem.Tests
{
    public class TelemetryDiagnosticControlsTest
    {
        private class FakeTelemetryClient : ITelemetryClient
        {
            public bool OnlineStatus { get; set; }

            public string SentMessage { get; private set; }

            public void Connect(string telemetryServerConnectionString)
            {
                OnlineStatus = true;
            }

            public void Disconnect()
            {
                OnlineStatus = false;
            }

            public void Send(string message)
            {
                SentMessage = message;
            }

            public string Receive()
            {
                return "Diagnostic info";
            }
        }

        [Fact]
        public void CheckTransmission_should_send_a_diagnostic_message_and_receive_a_status_message_response()
        {
            var fakeTelemetryClient = new FakeTelemetryClient();
            var controls = new TelemetryDiagnosticControls(fakeTelemetryClient);
            controls.CheckTransmission();
            Assert.Equal(TelemetryClient.DiagnosticMessage, fakeTelemetryClient.SentMessage);
            Assert.Equal("Diagnostic info", controls.DiagnosticInfo);
        }
    }
}
