using System.Text.Json.Serialization;

﻿namespace RoadProfitApp.CLI.Domain;

public sealed record WorkShift(
    Guid Id,
    DateTime StartedAt,
    int StartOdometer,
    DateTime EndedAt,
    int EndOdometer,
    decimal Revenue)
{
    [JsonIgnore]
    public int Distance => EndOdometer - StartOdometer;

    [JsonIgnore]
    public TimeSpan Duration => EndedAt - StartedAt;

    [JsonIgnore]
    public decimal RevenuePerKm => Distance > 0
        ? Revenue / (decimal)Distance
        : 0m;

    [JsonIgnore]
    public decimal RevenuePerHour => Duration > TimeSpan.Zero
        ? Revenue / (decimal)Duration.TotalHours
        : 0m;
}

public sealed record Refuel(
    DateTime OccurredAt,
    decimal Liters,
    decimal TotalCost,
    int Odometer,
    FuelType Type,
    Guid? id = null)
{
    public Guid Id { get; init; } = id ?? Guid.NewGuid();

    [JsonIgnore]
    public decimal PricePerLiter => Liters > 0
        ? TotalCost / Liters
        : 0m;
}

public sealed record ActiveShift(
    DateTime OccurredAt,
    int Odometer,
    Guid Id = default)
{
    public Guid Id { get; init; } = Id == Guid.Empty ? Guid.NewGuid() : Id;
}

public sealed record AppState
{
    public int LastKnownOdometer { get; init; }
    public DateTime LastEventAt { get; init; }

    [JsonConstructor]
    private AppState(int lastKnownOdometer, DateTime lastEventAt)
    {
        LastKnownOdometer = lastKnownOdometer;
        LastEventAt = lastEventAt;
    }

    public static AppState FromEvent(AppState? current, int eventOdometer, DateTime occurredAt)
    {
        if (current is null)
            return new AppState(eventOdometer, occurredAt);

        var latestOdometer = Math.Max(current.LastKnownOdometer, eventOdometer);
        var latestTime = occurredAt > current.LastEventAt ? occurredAt : current.LastEventAt;

        return new AppState(latestOdometer, latestTime);
    }
}

public sealed record Maintenance(
    DateTime OccurredAt,
    int Odometer,
    decimal TotalCost,
    MaintenanceType Type,
    string? Description);
