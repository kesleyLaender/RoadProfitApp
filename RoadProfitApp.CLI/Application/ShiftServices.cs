using RoadProfitApp.CLI.Infrastructure;
using RoadProfitApp.CLI.Domain;
namespace RoadProfitApp.CLI.Application;

public class ShiftServices(LocalStorage repo)
{
    public ErrorOr<Response> Open(OpenShiftRequest request)
    {
        if (repo.HasActiveShift())
            return Error.Conflict(
                "Já existe um turno em aberto!");

        if (repo.GetState()
            .IsFail(out var error, out var state))
            return error;

        var errors = new List<Error>();

        if (DomainPolicies.ValidateOdometer(
                state?.LastKnownOdometer,
                request.Odometer,
                request.IsConfirmed)
            .IsFail(out error))
                errors.AddRange(error);

        if (DomainPolicies.ResolveEventTime(
                request.MinutesAgo,
                state?.LastEventAt,
                request.RegisteredAt,
                request.IsConfirmed)
            .IsFail(out error, out var occurredAt))
                errors.AddRange(error);


        if (errors.Count > 0)
            return errors;

        var shift = new ActiveShift(
            occurredAt,
            request.Odometer);

        if (repo.Save(shift)
            .IsFail(out error))
            return error;
        
        var warnings = new List<string>();

        var newState = AppState.FromEvent(state, request.Odometer, occurredAt);

        if (repo.Save(newState)
            .IsFail(out error))
            warnings.Add($"Falha ao atualizar estado: {error.FirstMessage}");

        return new Response(warnings);
    }


    public ErrorOr<Response> Close(CloseShiftRequest request)
    {
        if (repo.HasActiveShift() is false)
            return Error.Conflict(
                "Não existe um turno ativo para fechar.");

        if (repo.GetState()
            .IsFail(out var error, out var state))
            return error;

        var errors = new List<Error>();

        if (request.Revenue <= 0)
            errors.Add( Error.Validation(
                "O faturamento deve ser maior que zero."));

        const decimal MaxRevenue = 1000m;

        if (request.Revenue >= MaxRevenue && request.IsConfirmed is false)
            errors.Add( Error.Confirmation(
                $"Faturamento suspeito de {request.Revenue}."));

        if (DomainPolicies.ValidateOdometer(
                state?.LastKnownOdometer,
                request.Odometer,
                request.IsConfirmed)
            .IsFail(out error))
            errors.AddRange(error);

        if (DomainPolicies.ResolveEventTime(
                request.MinutesAgo,
                state?.LastEventAt,
                request.RegisteredAt,
                request.IsConfirmed)
            .IsFail(out error, out var occurredAt))
            errors.AddRange(error);

        if (errors.Count > 0)
            return errors;

        if (repo.GetActiveShift().IsFail(out error, out var activeShift))
            return error;

        var workShift = new WorkShift(
            activeShift.Id,
            activeShift.OccurredAt,
            activeShift.Odometer,
            occurredAt,
            request.Odometer,
            request.Revenue);

        if (repo.Save(workShift).IsFail(out error))
            return error;

        var warnings = new List<string>();

        if (repo.DeleteActiveShift().IsFail(out error))
            warnings.Add($"Falha ao deletar turno ativo: {error.FirstMessage}");

        var newState = AppState.FromEvent(state, request.Odometer, occurredAt);

        if (repo.Save(newState).IsFail(out error))
            warnings.Add($"Falha ao atualizar estado: {error.FirstMessage}");

        return new Response(warnings);
            
    }

    
}
