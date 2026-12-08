using RoadProfitApp.CLI.Application;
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

        var forceOption = new Option<bool> ("--force", "-f")
        {
            Description = "Força o registro ignorando avisos.",
            Recursive = true
        };

        var rootCommand = new RootCommand("RoadProfit CLI");
        rootCommand.Options.Add(forceOption);
        
        foreach(Command command in Commands.Commands.Build(
            shiftService,
            refuelService,
            maintService,
            forceOption
        ))
        {
            rootCommand.Subcommands.Add(command);
        }

        return rootCommand.Parse(args).Invoke();

        
    }

}








    
