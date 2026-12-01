using RoadProfitApp.CLI.Domain;

namespace RoadProfitApp.CLI.Application;

public sealed record OpenShiftRequest
{
    public DateTime OccurredAt { get; }
    public int StartOdometer {  get; }
    public DateTime RegisteredAt { get; }
    public bool IsConfirmed { get; }

    private OpenShiftRequest(
        DateTime occurredAt,
        int startOdometer,
        DateTime registeredAt,
        bool isConfirmed )
    {
        OccurredAt = occurredAt;
        StartOdometer = startOdometer;
        RegisteredAt = registeredAt;
        IsConfirmed = isConfirmed;
    }

    public static ErrorOr<OpenShiftRequest> Create(
        int minutesAgo,
        int startOdometer,
        DateTime registeredAt,
        bool odometerIsConfirmed = false,
        bool timeIsConfirmed = false)
    {
        if (startOdometer <= 0)
            return Error.Validation(
                "Odometro deve ser maior que zero.");

        if(DomainPolicies.ResolveEventTime(
                            minutesAgo,
                            registeredAt,
                            timeIsConfirmed)
        .IsFail(out var occurredAt, out var error))
        return error;                    

        var request = new OpenShiftRequest(
            occurredAt,
            startOdometer,
            registeredAt,
            odometerIsConfirmed);

        return request;
    }

}


public sealed record CloseShiftRequest
{
    public DateTime OccurredAt { get; }
    public int EndOdometer { get; }
    public decimal Revenue { get; }
    public DateTime RegisteredAt { get; }
    public bool IsConfirmed { get; }

    private CloseShiftRequest(
        DateTime occurredAt,
        int endOdometer,
        decimal revenue,
        DateTime registeredAt,
        bool isConfirmed)
    {
        OccurredAt = occurredAt;
        EndOdometer = endOdometer;
        Revenue = revenue;
        RegisteredAt = registeredAt;
        IsConfirmed = isConfirmed;
    }

    public static ErrorOr<CloseShiftRequest> Create(
        int minutesAgo,
        int endOdometer,
        decimal revenue,
        DateTime registeredAt,
        bool odometerIsConfirmed = false,
        bool timeIsConfirmed = false)
    {
        const decimal MaxRevenue = 1000m;

        if (revenue <= 0)
            return Error.Validation(
                "O faturamento deve ser maior que zero.");

        if (revenue >= MaxRevenue)
            return Error.Validation(
                $"Faturamento suspeito de {revenue}.");

        if (endOdometer <= 0)
            return Error.Validation(
                "Odometro deve ser maior que zero.");

        if(DomainPolicies.ResolveEventTime(
                            minutesAgo,
                            registeredAt,
                            timeIsConfirmed)
        .IsFail(out var occurredAt, out var error))
        return error;

        var request = new CloseShiftRequest(
            occurredAt,
            endOdometer,
            revenue,
            registeredAt,
            odometerIsConfirmed);

        return request;
    }
}

