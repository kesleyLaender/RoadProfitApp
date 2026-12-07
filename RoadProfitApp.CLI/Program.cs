using RoadProfitApp.CLI.Application;
using RoadProfitApp.CLI.Commands;
using RoadProfitApp.CLI.Common;
using RoadProfitApp.CLI.Infrastructure;
using System.CommandLine;

namespace RoadProfitApp.CLI;

public class Program
{
    public static int Main(string[] args)
    {
        var paths = new AppPaths();
        var logger = new FileLogger(paths);
        var repo = new LocalStorage(paths, logger);
        var shiftService = new ShiftServices(repo);
        var refuelService = new RefuelServices(repo);
        var maintService = new MaintenanceServices(repo);

        var rootCommand = new RootCommand("RoadProfit CLI");
        rootCommand.Subcommands.Add(Commands.Commands.Build(shiftService, refuelService, maintService));

        return rootCommand.Parse(args).Invoke();

        
    }

}








    
