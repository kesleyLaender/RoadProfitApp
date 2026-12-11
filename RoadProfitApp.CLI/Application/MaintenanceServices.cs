using RoadProfitApp.CLI.Infrastructure;
using RoadProfitApp.CLI.Domain;

namespace RoadProfitApp.CLI.Application;

public class MaintenanceServices(LocalStorage repo)
{
    public ErrorOr<Response> Register(MaintenanceRequest request)
    {
        if(repo.GetState().IsFail(out var error, out var state))
            return error;

        var errors = new List<Error>();

        if(request.TotalCost <= 0)
            errors.Add(Error.Validation(
                "Valor total deve ser maior que zero."));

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

        var maintenance = new Maintenance(
            occurredAt,
            request.Odometer,
            request.TotalCost,
            request.Type,
            request.Description);

        if(repo.Save(maintenance).IsFail(out error))
            return error;

        var warnings = new List<string>(0);

        var newState = AppState.FromEvent(state, request.Odometer, occurredAt);

        if(repo.Save(newState).IsFail(out error))
            warnings.Add($"Falha ao atualizar o estado:\n{error.FirstMessage}");

        return new Response(warnings);    
    }

}
