using FlightTelemetry.Models;

namespace FlightTelemetry.Services
{
    public  sealed class AnomalyDetector
    {
        public IReadOnlyList<AnomalyAlert> Evaluate(TelemetryPacket packet)
        {
            var alerts = new List<AnomalyAlert>();
            // Excessive bank angle control (if the absolute value is greater than 45 degrees)
            if (Math.Abs(packet.RollDegrees)> 45)
            {
                alerts.Add(new AnomalyAlert(
                    FlightId: packet.FlightId,
                    Timestamp: packet.Timestamp,
                    Severity: AlertSeverity.Critical,
                    RuleName: "HighBankAngle",
                    Message: $"Bank angle exceeded critical threshold ({packet.RollDegrees:F1}°).",
                    TriggeredValue: packet.RollDegrees
                ));
            }
            //Low battery or fuel warning
            if (packet.BatteryOrFuelPercentage <= 15)
            {
                alerts.Add(new AnomalyAlert(
                    FlightId: packet.FlightId,
                    Timestamp: packet.Timestamp,
                    Severity: AlertSeverity.Warning,
                    RuleName: "LowEnergy",
                    Message: $"Energy level is critically low ({packet.BatteryOrFuelPercentage:F1}%).",
                    TriggeredValue: packet.BatteryOrFuelPercentage
                ));
            }
            //Unexpected rapid descent during cruise phase 
            if (packet.Phase == FlightPhase.Cruise && packet.VerticalSpeedFpm < -1200.0)
            {
                alerts.Add(new AnomalyAlert(
                    FlightId: packet.FlightId,
                    Timestamp: packet.Timestamp,
                    Severity: AlertSeverity.Critical,
                    RuleName: "UnexpectedDescent",
                    Message: $"Rapid vertical descent detected during cruise ({packet.VerticalSpeedFpm:F0} fpm).", 
                    TriggeredValue: packet.VerticalSpeedFpm
                ));

            }
            return alerts;
        }
    }
}
