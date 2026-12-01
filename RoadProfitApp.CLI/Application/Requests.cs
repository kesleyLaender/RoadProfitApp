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

public sealed record RefuelRequest
{
    public DateTime OccurredAt { get; }
    public int Odometer { get; }
    public decimal TotalCost { get; }
    public decimal Liters { get; }
    public DateTime RegisteredAt { get; }
    public bool IsConfirmed { get; }

    private RefuelRequest(
        DateTime occurredAt,
        int odometer,
        decimal totalCost,
        decimal liters,
        DateTime registeredAt,
        bool IsConfirmed)
    {
        OccurredAt = occurredAt;
        Odometer = odometer;
        TotalCost = totalCost;
        Liters = liters;
        RegisteredAt = registeredAt;
        IsConfirmed = isConfirmed;
    }

    public ErrorOr<RefuelRequest> Create(
        DateTime registeredAt,
        int minutesAgo,
        int odometer,
        decimal totalCost,
        decimal liters,
        bool odometerIsConfirmed,
        bool timeIsConfirmed)
    {

        const decimal MaxAmount = 300m;
        const decimal MaxLiters = 55m;

        if(totalCost is <= 0 or > MaxAmount)
            return Error.Validation(
                $"Valor abastecido deve ser maior que zero e menor que {MaxAmount}");
        
        if(liters is <= 0 or > MaxLiters)
            return Error.Validation(
                $"Volume abastecido deve ser maior que zero e menor que {MaxLiters}");

        if(odometer <= 0)
            return Error.Validation(
                "Odometro deve ser maior que zero");

        if(DomainPolicies.ResolveEventTime(
            minutesAgo,
            registeredAt,
            timeIsConfirmed)
        .IsFail(out var occurredAt, out var error))
            return error;

        var request = new RefuelRequest(
                            occurredAt,
                            odometer,
                            totalCost,
                            liters,
                            registeredAt,
                            odometerIsConfirmed);

        return request;
    }
}

