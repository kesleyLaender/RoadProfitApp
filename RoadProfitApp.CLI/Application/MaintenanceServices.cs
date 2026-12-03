using RoadProfitApp.CLI.Infrastructure;
using RoadProfitApp.CLI.Domain;

namespace RoadProfitApp.CLI.Application;

public class MaintenanceServices(LocalStorage repo)
{
    public ErrorOr<Response> Register(MaintenanceRequest request)
    {
        if(repo.GetState().IsFail(out var error, out var state))
            return error;

        if(DomainPolicies.ResolveEventTime()
    }

}