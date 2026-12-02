using RoadProfitApp.CLI.Infrastructure;
using RoadProfitApp.CLI.Domain;
namespace RoadProfitApp.CLI.Application;

public class ShiftServices(LocalStorage repo)
{
    public ErrorOr<ShiftResponse> Open(OpenShiftRequest request)
    {
        if (repo.HasActiveShift())
            return Error.Conflict(
                "Já existe um turno em aberto!");

        if (repo.GetState()
            .IsFail(out var state, out var error))
            return error;

        var errors = new List<Error>();

        if (DomainPolicies.ResolveEventTime(
                request.MinutesAgo,
                state?.LastEventAt,
                request.RegisteredAt,
                request.IsConfirmed)
            .IsFail(out var occurredAt, out error))
                errors.AddRange(error);

        if (DomainPolicies.ValidateOdometer(
                state?.LastKnownOdometer,
                request.StartOdometer,
                request.IsConfirmed)
            .IsFail(out error))
                errors.AddRange(error);

        if (errors.Count > 0)
            return errors;

        var shift = new ActiveShift(
            occurredAt,
            request.StartOdometer);

        if (repo.Save(shift)
            .IsFail(out error))
            return error;
        
        var warnings = new List<string>();

        var newState = new AppState(request.StartOdometer, occurredAt);
        if (repo.Save(newState)
            .IsFail(out error))
            warnings.Add($"Falha ao atualizar estado: {error[0].Message}");

        return new ShiftResponse(warnings);
    }


    public ErrorOr<ShiftResponse> Close(CloseShiftRequest request)
    {
        if (repo.HasActiveShift() is false)
            return Error.Conflict(
                "Não existe um turno ativo para fechar.");

        if (repo.GetState()
            .IsFail(out var state, out var error))
            return error;

        var errors = new List<Error>();

        if (request.Revenue <= 0)
            errors.Add( Error.Validation(
                "O faturamento deve ser maior que zero."));

        const decimal MaxRevenue = 1000m;

        if (request.Revenue >= MaxRevenue && request.IsConfirmed is false)
            errors.Add( Error.Confirmation(
                $"Faturamento suspeito de {request.Revenue}."));

        if (DomainPolicies.ResolveEventTime(
                request.MinutesAgo,
                state?.LastEventAt,
                request.RegisteredAt,
                request.IsConfirmed)
            .IsFail(out var occurredAt, out error))
            errors.AddRange(error);

        if (DomainPolicies.ValidateOdometer(
                state?.LastKnownOdometer,
                request.EndOdometer,
                request.IsConfirmed)
            .IsFail(out error))
            errors.AddRange(error);

        if (errors.Count > 0)
            return errors;

        if (repo.GetActiveShift().IsFail(out var activeShift, out error))
            return error;

        var workShift = new WorkShift(
            activeShift.Id,
            activeShift.StartedAt,
            activeShift.StartOdometer,
            occurredAt,
            request.EndOdometer,
            request.Revenue);

        if (repo.Save(workShift).IsFail(out error))
            return error;

        var warnings = new List<string>();

        if (repo.DeleteActiveShift().IsFail(out error))
            warnings.Add($"Falha ao deletar turno ativo: {error[0].Message}");

        var newState = new AppState(request.EndOdometer, occurredAt);

        if (repo.Save(newState).IsFail(out error))
            warnings.Add($"Falha ao atualizar estado: {error[0].Message}");

        return new ShiftResponse(warnings);
            
    }

    public sealed record ShiftResponse(List<string> Warnings)
    {
        public ShiftResponse() : this([]) { }
    }
}
