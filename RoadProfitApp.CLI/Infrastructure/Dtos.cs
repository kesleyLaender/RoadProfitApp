namespace RoadProfitApp.CLI.Infrastructure;

public record ActiveShift(
    DateTime StartedAt,
    int StartOdometer,
    Guid? id = null)
{
    public Guid Id { get; init; } = id ?? Guid.NewGuid();
}

public record AppState(int LastKnownOdometer, DateTime UpdatedAt);
