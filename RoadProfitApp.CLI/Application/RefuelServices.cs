using RoadProfitApp.CLI.Domain;
using RoadProfitApp.CLI.Infrastructure;
namespace RoadProfitApp.CLI.Application;

public class RefuelServices(LocalStorage repo)
{
    public ErrorOr<Response> Register(RefuelRequest request)
    {
        if(repo.GetState().IsFail(out var error, out var state))
            return error;

        var errors = new List<Error>();

        const decimal MaxAmount = 300m;
        const decimal MaxLiters = 55m;

        if (request.TotalCost is <= 0 or > MaxAmount)
            errors.Add( Error.Validation(
                $"Valor abastecido deve ser maior que zero e menor que {MaxAmount}"));

        if (request.Liters is <= 0 or > MaxLiters)
            errors.Add( Error.Validation(
                $"Volume abastecido deve ser maior que zero e menor que {MaxLiters}"));

        if(DomainPolicies.ValidateOdometer(
            state?.LastKnownOdometer,
            request.Odometer,
            request.IsConfirmed)
        .IsFail(out error))
            errors.AddRange(error);

        if(DomainPolicies.ResolveEventTime(
            request.MinutesAgo,
            state?.LastEventAt,
            request.RegisteredAt,
            request.IsConfirmed)
        .IsFail(out error, out var occurredAt))
            errors.AddRange(error);

        if(errors.Count > 0)
            return errors;

        var refuel = new Refuel(
            occurredAt,
            request.Liters,
            request.TotalCost,
            request.Odometer,
            request.Type);

        if(repo.Save(refuel).IsFail(out error))
            return error;

        var warnings = new List<string>();
        var newState = AppState.FromEvent(state, request.Odometer, occurredAt);

        if(repo.Save(newState).IsFail(out error))
            warnings.Add($"Falha ao atualizar o estado.\n{error.FirstMessage}");

        return new Response(warnings);
    }
}
