using RoadProfitApp.CLI.Domain;
using RoadProfitApp.CLI.Infrastructure;
namespace RoadProfitApp.CLI.Application;

public class RefuelServices(LocalStorage repo)
{
    public ErrorOr<Success> Register(RefuelRequest request)
    {
        const decimal MaxAmount = 300m;
        const decimal MaxLiters = 55m;

        if (totalCost is <= 0 or > MaxAmount)
            return Error.Validation(
                $"Valor abastecido deve ser maior que zero e menor que {MaxAmount}");

        if (liters is <= 0 or > MaxLiters)
            return Error.Validation(
                $"Volume abastecido deve ser maior que zero e menor que {MaxLiters}");

    }
}