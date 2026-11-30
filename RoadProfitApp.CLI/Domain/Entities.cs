using RoadProfitApp;

namespace RoadProfitApp.CLI.Domain;

public sealed record WorkShift(
    Guid Id,
    DateTime StartedAt,
    int StartOdometer,
    DateTime EndedAt,
    int EndOdometer,
    decimal Revenue)
{

    //Propriedades Calculadas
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

public sealed record Refueling(
    DateTime OccurredAt,
    decimal Liters,
    decimal TotalCost,
    int Odometer,
    Guid? id = null)
{
    public Guid Id { get; init; } = id ?? Guid.NewGuid();

    [JsonIgnore]
    public decimal PricePerLiter => Liters > 0
        ? TotalCost / Liters
        : 0m;
}
