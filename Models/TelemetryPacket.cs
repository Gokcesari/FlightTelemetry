namespace FlightTelemetry.Models;

public sealed record TelemetryPacket(

    string FlightId,
    DateTimeOffset Timestamp,
    FlightPhase Phase,
    int Tick,
    double Latitude,
    double Longitude,
    double AltitudeMeters,
    double GroundSpeedKnots,
    double VerticalSpeedFpm,
    double RollDegrees,
    double PitchDegrees,
    double BatteryOrFuelPercentage
  );
    public enum FlightPhase
    {
    
        Takeoff,
        Climb,
        Cruise,
        Descent,
        Landing,
        
    }

