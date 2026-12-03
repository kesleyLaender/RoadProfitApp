using RoadProfitApp.CLI.Domain;

namespace RoadProfitApp.CLI.Application;

public sealed record OpenShiftRequest(
    DateTime RegisteredAt,
    int MinutesAgo,
    int StartOdometer,
    bool IsConfirmed);


public sealed record CloseShiftRequest(
    DateTime RegisteredAt,
    int MinutesAgo,
    int EndOdometer,
    decimal Revenue,
    bool IsConfirmed);

public sealed record RefuelRequest(
    DateTime RegisteredAt,
    int MinutesAgo,
    int Odometer,
    decimal TotalCost,
    decimal Liters,
    bool IsConfirmed = false);


public sealed record Response(List<string> Warnings)
    {
        public Response() : this([]) { }
    }
