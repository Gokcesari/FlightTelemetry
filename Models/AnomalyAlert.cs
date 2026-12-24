namespace FlightTelemetry.Models
{
    public sealed record AnomalyAlert(
        string FlightId,
        DateTimeOffset Timestamp,
        AlertSeverity Severity,
        string RuleName,
        string Message,
        double TriggeredValue 
        );
    public enum AlertSeverity
    {
        Info,
        Warning,
        Critical
    }

}
