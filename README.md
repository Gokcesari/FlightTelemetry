# FlightTelemetry & Anomaly Detector

Real-time UAV flight telemetry simulation and anomaly detection web application built with **C#**, **.NET 9 (ASP.NET Core Web API)**, **SignalR**, and **Swagger / OpenAPI**.

## Features
- **Live Telemetry Streaming:** Simulates `UAV-TR-01` sensor packets via `FlightSimulatorService` and pushes updates over SignalR (`/hubs/telemetry`).
- **Anomaly Detection:** Evaluates incoming packets for `HighBankAngle`, `LowEnergy`, and `UnexpectedDescent` conditions.
- **REST & Swagger UI:** Exposes endpoints for telemetry snapshots and alerts with interactive OpenAPI documentation.
- **Web Dashboard:** Ground Control Station style HTML/CSS frontend displaying live metrics and anomaly alerts.

## Running Locally
```bash
dotnet run
