using RoadProfitApp.CLI.Domain;

namespace RoadProfitApp.CLI.Application;

public sealed record OpenShiftRequest
{
    public int StartOdometer {  get; }
    public DateTime RegisteredAt { get; }
    public bool IsConfirmed { get; }

    private OpenShiftRequest(
        int startOdometer,
        DateTime registeredAt,
        bool isConfirmed )
    {
        StartOdometer = startOdometer;
        RegisteredAt = registeredAt;
        IsConfirmed = timeIsConfirmed;
    }

    public static ErrorOr<OpenShiftRequest> Create(
        int minutesAgo,
        int startOdometer,
        DateTime registeredAt,
        bool isConfirmed = false)
    {               
        var request = new OpenShiftRequest(
            startOdometer,
            registeredAt,
            isConfirmed);

        return request;
    }

}


public sealed record CloseShiftRequest
{
    public int EndOdometer { get; }
    public decimal Revenue { get; }
    public DateTime RegisteredAt { get; }
    public bool IsConfirmed { get; }

    private CloseShiftRequest(
        int endOdometer,
        decimal revenue,
        DateTime registeredAt,
        bool isConfirmed)
    {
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
        bool isConfirmed = false)
    {
        const decimal MaxRevenue = 1000m;

        if (revenue <= 0)
            return Error.Validation(
                "O faturamento deve ser maior que zero.");

        if (revenue >= MaxRevenue && isConfirmed is false)
            return Error.Confirmation(
                $"Faturamento suspeito de {revenue}.");

        var request = new CloseShiftRequest(
            endOdometer,
            revenue,
            registeredAt,
            isConfirmed);

        return request;
    }
}

public sealed record RefuelRequest
{
    public int Odometer { get; }
    public decimal TotalCost { get; }
    public decimal Liters { get; }
    public DateTime RegisteredAt { get; }
    public bool IsConfirmed { get; }

    private RefuelRequest(
        int odometer,
        decimal totalCost,
        decimal liters,
        DateTime registeredAt,
        bool isConfirmed)
    {
        Odometer = odometer;
        TotalCost = totalCost;
        Liters = liters;
        RegisteredAt = registeredAt;
        IsConfirmed = isConfirmed;
    }

    public static ErrorOr<RefuelRequest> Create(
        DateTime registeredAt,
        int minutesAgo,
        int odometer,
        decimal totalCost,
        decimal liters,
        bool isConfirmed = false)
    {

        const decimal MaxAmount = 300m;
        const decimal MaxLiters = 55m;

        if(totalCost is <= 0 or > MaxAmount)
            return Error.Validation(
                $"Valor abastecido deve ser maior que zero e menor que {MaxAmount}");
        
        if(liters is <= 0 or > MaxLiters)
            return Error.Validation(
                $"Volume abastecido deve ser maior que zero e menor que {MaxLiters}");

        var request = new RefuelRequest(
                            odometer,
                            totalCost,
                            liters,
                            registeredAt,
                            isConfirmed);

        return request;
    }
}

