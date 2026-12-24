using FlightTelemetry.Hubs;
using FlightTelemetry.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<AnomalyDetector>();
builder.Services.AddSingleton<TelemetryStore>();
builder.Services.AddHostedService<FlightSimulatorService>();
builder.Services.AddSignalR()
    .AddJsonProtocol(options =>
    {
        options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapHub<TelemetryHub>("/hubs/telemetry");

app.MapGet("/api/telemetry/latest", (TelemetryStore store) =>
    store.LatestPacket is null ? Results.NotFound() : Results.Ok(store.LatestPacket));

app.MapGet("/api/telemetry/history", (TelemetryStore store) =>
    Results.Ok(store.GetRecentPackets()));

app.MapGet("/api/alerts", (TelemetryStore store) =>
    Results.Ok(store.GetRecentAlerts()));

app.Run();
