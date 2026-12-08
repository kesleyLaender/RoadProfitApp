using RoadProfitApp.CLI.Domain;

namespace RoadProfitApp.CLI.Application;

public sealed record OpenShiftRequest(
    DateTime RegisteredAt,
    int? MinutesAgo,
    int Odometer,
    bool IsConfirmed = false);


public sealed record CloseShiftRequest(
    DateTime RegisteredAt,
    int? MinutesAgo,
    int Odometer,
    decimal Revenue,
    bool IsConfirmed = false);

public sealed record RefuelRequest(
    DateTime RegisteredAt,
    int? MinutesAgo,
    int Odometer,
    decimal TotalCost,
    decimal Liters,
    FuelType Type,
    bool IsConfirmed = false);

public sealed record MaintenanceRequest(
    int? MinutesAgo,
    DateTime RegisteredAt,
    int Odometer,
    decimal TotalCost,
    MaintenanceType Type,
    bool IsConfirmed = false,
    string? Description = null);

public sealed record Response(List<string> Warnings)
    {
        public Response() : this([]) { }
    }
