using System.Collections.Concurrent;
using FlightTelemetry.Models;

namespace FlightTelemetry.Services
{
    public sealed class TelemetryStore
    {
        private readonly ConcurrentQueue<TelemetryPacket> recentPackets = new();
        private readonly ConcurrentQueue<AnomalyAlert> recentAlerts = new();
        private const int MaxItems = 200;

        public TelemetryPacket? LatestPacket
        {
            get; private set;
        }
        
        public void AddPacket(TelemetryPacket packet)
        {
            LatestPacket = packet;
            recentPackets.Enqueue(packet);
            while (recentPackets.Count > MaxItems && recentPackets.TryDequeue(out _))
            {
            }
        }

        public void AddAlert(AnomalyAlert alert)
        {
            recentAlerts.Enqueue(alert);
            while (recentAlerts.Count > MaxItems && recentAlerts.TryDequeue(out _))
            {
            }
        }
        public IReadOnlyList<TelemetryPacket> GetRecentPackets() => recentPackets.ToArray();
        public IReadOnlyList<AnomalyAlert> GetRecentAlerts() => recentAlerts.ToArray();


    }
}
