using RoadProfitApp.CLI.Infrastructure;
using RoadProfitApp.CLI.Domain;
namespace RoadProfitApp.CLI.Application;

public class ShiftServices(LocalStorage repo)
{
    public ErrorOr<Success> Open(OpenShiftRequest request)
    {
        if (repo.HasActiveShift())
            return Error.Conflict(
                "Já existe um turno em aberto!");

        if (repo.GetLastKnownOdometer()
            .IsFail(out var lastOdometer, out var error))
            return error;

        if (DomainPolicies.ValidateOdometer(
                                            lastOdometer, 
                                            request.StartOdometer,
                                            request.IsConfirmed)
            .IsFail(out error))
            return error;

        var shift = new ActiveShift(
            request.OccurredAt,
            request.StartOdometer);

        if (repo.Save(shift)
            .IsFail(out error))
            return error;

        return (repo.Save(
                         request.StartOdometer,
                         request.RegisteredAt)
            .IsFail(out error))
            ? Result.Success.WithWarning("Turno salvo, mas estado não foi atualizado.", error.Message)
            : Result.Success;
    }


    public ErrorOr<Success> Close(CloseShiftRequest request)
    {
        if (repo.HasActiveShift() is false)
            return Error.Conflict(
                "Não existe um turno ativo para fechar.");

        if (repo.GetLastKnownOdometer()
            .IsFail(out var lastOdometer, out var error))
            return error;

        if (DomainPolicies.ValidateOdometer(
                                            lastOdometer,
                                            request.EndOdometer,
                                            request.IsConfirmed)
            .IsFail(out error))
            return error;

        if (repo.GetActiveShift().IsFail(out var activeShift, out error))
            return error;

        var workShift = new WorkShift(
            activeShift.Id,
            activeShift.StartedAt,
            activeShift.StartOdometer,
            request.OccurredAt,
            request.EndOdometer,
            request.Revenue);

        if (repo.Save(workShift).IsFail(out error))
            return error;

        repo.DeleteActiveShift();

        return repo.Save(
                        request.EndOdometer,
                        request.RegisteredAt)
            .IsFail(out error)
            ? Result.Success.WithWarning("Turno salvo, mas estado não pode ser atualizado.", error.Message)
            : Result.Success;
    }
}
