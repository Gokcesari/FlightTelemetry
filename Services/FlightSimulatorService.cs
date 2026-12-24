using FlightTelemetry.Hubs;
using FlightTelemetry.Models;
using Microsoft.AspNetCore.SignalR;

namespace FlightTelemetry.Services;

public sealed class FlightSimulatorService : BackgroundService
{
    private const double FeetPerMinuteToMetersPerSecond = 0.00508;
    private const double StepSeconds = 1.0;

    private readonly AnomalyDetector detector;
    private readonly TelemetryStore store;
    private readonly IHubContext<TelemetryHub> hubContext;
    private readonly ILogger<FlightSimulatorService> logger;

    public FlightSimulatorService(
        AnomalyDetector detector,
        TelemetryStore store,
        IHubContext<TelemetryHub> hubContext,
        ILogger<FlightSimulatorService> logger)
    {
        this.detector = detector;
        this.store = store;
        this.hubContext = hubContext;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        const string flightId = "UAV-TR-01";
        double lat = 41.0082;
        double lon = 28.9784;
        double altitude = 120.0;
        double speed = 65.0;
        double battery = 96.0;
        int tick = 0;

        while (!stoppingToken.IsCancellationRequested)
        {
            tick++;
            int cycleTick = ((tick - 1) % 70) + 1;

            if (cycleTick == 1 && tick > 1)
            {
                lat = 41.0082;
                lon = 28.9784;
                altitude = 120.0;
                speed = 65.0;
                battery = 96.0;
                logger.LogInformation("[SIM] Sortie reset for {FlightId}.", flightId);
            }

            FlightPhase phase = cycleTick switch
            {
                <= 6 => FlightPhase.Takeoff,
                <= 18 => FlightPhase.Climb,
                <= 48 => FlightPhase.Cruise,
                <= 60 => FlightPhase.Descent,
                _ => FlightPhase.Landing
            };

            double verticalSpeed = phase switch
            {
                FlightPhase.Takeoff => 700.0,
                FlightPhase.Climb => 1000.0,
                FlightPhase.Cruise => 0.0,
                FlightPhase.Descent => -700.0,
                _ => -450.0
            };

            double roll = Math.Sin(cycleTick * 0.35) * 12.0;
            double pitch = phase switch
            {
                FlightPhase.Climb => 8.5,
                FlightPhase.Descent => -6.0,
                FlightPhase.Landing => -4.0,
                _ => 1.5
            };

            if (cycleTick == 24)
            {
                roll = 54.0;
            }
            else if (cycleTick == 36)
            {
                verticalSpeed = -1850.0;
            }

            double deltaMeters = verticalSpeed * FeetPerMinuteToMetersPerSecond * StepSeconds;
            altitude = Math.Max(0.0, altitude + deltaMeters);

            speed = phase switch
            {
                FlightPhase.Takeoff => 55.0 + cycleTick * 2.0,
                FlightPhase.Climb => 82.0,
                FlightPhase.Cruise => 105.0,
                FlightPhase.Descent => 88.0,
                _ => Math.Max(20.0, 60.0 - (cycleTick - 60) * 3.0)
            };

            lat += 0.00018;
            lon += 0.00022;

            double drainPerTick = phase == FlightPhase.Climb ? 0.32 : 0.22;
            battery = Math.Max(0.0, battery - drainPerTick);

            var packet = new TelemetryPacket(
                FlightId: flightId,
                Tick: tick,
                Timestamp: DateTimeOffset.UtcNow,
                Phase: phase,
                Latitude: Math.Round(lat, 5),
                Longitude: Math.Round(lon, 5),
                AltitudeMeters: Math.Round(altitude, 1),
                GroundSpeedKnots: Math.Round(speed, 1),
                VerticalSpeedFpm: Math.Round(verticalSpeed, 0),
                RollDegrees: Math.Round(roll, 1),
                PitchDegrees: Math.Round(pitch, 1),
                BatteryOrFuelPercentage: Math.Round(battery, 1)
            );

            store.AddPacket(packet);
            await hubContext.Clients.All.SendAsync("TelemetryReceived", packet, stoppingToken);

            IReadOnlyList<AnomalyAlert> alerts = detector.Evaluate(packet);
            foreach (AnomalyAlert alert in alerts)
            {
                store.AddAlert(alert);
                await hubContext.Clients.All.SendAsync("AnomalyDetected", alert, stoppingToken);
                logger.LogWarning(
                    "[ALERT] {Severity} | {Rule} | {Message}",
                    alert.Severity,
                    alert.RuleName,
                    alert.Message);
            }

            if (cycleTick % 5 == 0)
            {
                logger.LogInformation(
                    "[TELEMETRY] {FlightId} | {Phase} | Alt: {Alt:F1}m | Roll: {Roll:F1} deg | Bat: {Bat:F1}%",
                    packet.FlightId,
                    packet.Phase,
                    packet.AltitudeMeters,
                    packet.RollDegrees,
                    packet.BatteryOrFuelPercentage);
            }

            await Task.Delay(TimeSpan.FromSeconds(StepSeconds), stoppingToken);
        }
    }
}
