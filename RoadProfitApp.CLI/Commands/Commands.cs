using RoadProfitApp.CLI.Application;
using System.CommandLine;

namespace RoadProfitApp.CLI.Commands;

public class Commands
{
    public static Command Build(
        ShiftServices shiftService,
        RefuelServices refuelService,
        MaintenanceServices maintenanceService)
    {
        var shiftCommand = new Command("shift", "Gerencia turnos de trabalho.");

        shiftCommand.Subcommands.Add(BuildOpenCommand(shiftService));
        shiftCommand.Subcommands.Add(BuildCloseCommand(shiftService));
        shiftCommand.Subcommands.Add(BuildRefuelCommand(refuelService));
        shiftCommand.Subcommands.Add(BuildMaintenanceCommand(maintenanceService));

        return shiftCommand;
    }

    private static Command BuildOpenCommand(ShiftServices shiftService)
    {
        var forceOption = new Option<bool>("--force", "-f")
        {
            Description = "Força a abertura ignorando avisos"
        };

        var openCommand = new Command("open", "Abre um novo turno de trabalho")
        {
            forceOption
        };

        openCommand.SetAction(parseResult =>
        {
            var odometer = Helpers.ReadInt("Odômetro atual do veículo (km): ");
            var minutesAgo = Helpers.ReadOptionalInt("Há quantos minutos o turno começou? (Enter para agora): ");

            var request = new OpenShiftRequest(
                RegisteredAt: DateTime.Now,
                MinutesAgo: minutesAgo,
                Odometer: odometer,
                IsConfirmed: parseResult.GetValue(forceOption));

            return Helpers.HandleResult(shiftService.Open(request), "Turno aberto com sucesso");
        });

        return openCommand;
    }

    private static Command BuildCloseCommand(ShiftServices shiftService)
    {
        var forceOption = new Option<bool>("--force", "-f")
        {
            Description = "Força o fechamento ignorando avisos"
        };

        var closeCommand = new Command("close", "Encerra o turno de trabalho atual")
        {
            forceOption
        };

        closeCommand.SetAction(parseResult =>
        {
            var odometer = Helpers.ReadInt("Odômetro final do veículo (km): ");
            var revenue = Helpers.ReadDecimal("Faturamento bruto do turno (R$): ");
            var minutesAgo = Helpers.ReadOptionalInt("Há quantos minutos o turno encerrou? (Enter para agora): ");

            var request = new CloseShiftRequest(
                RegisteredAt: DateTime.Now,
                MinutesAgo: minutesAgo,
                Odometer: odometer,
                Revenue: revenue,
                IsConfirmed: parseResult.GetValue(forceOption));

            return Helpers.HandleResult(shiftService.Close(request), "Turno encerrado com sucesso.");
        });

        return closeCommand;
    }

    private static Command BuildRefuelCommand(RefuelServices refuelService)
    {
        var forceOption = new Option<bool>("--force", "-f")
        {
            Description = "Força o registro ignorando avisos"
        };

        var refuelCommand = new Command("refuel", "Registra um abastecimento")
        {
            forceOption
        };

        refuelCommand.SetAction(parseResult =>
        {
            // TODO: plugar RefuelRequest e refuelService.Register(...)
            Console.WriteLine("Comando refuel ainda não implementado.");
            return 0;
        });

        return refuelCommand;
    }

    private static Command BuildMaintenanceCommand(MaintenanceServices maintenanceService)
    {
        var forceOption = new Option<bool>("--force", "-f")
        {
            Description = "Força o registro ignorando avisos"
        };

        var maintenanceCommand = new Command("maintenance", "Registra uma manutenção")
        {
            forceOption
        };

        maintenanceCommand.SetAction(parseResult =>
        {
            // TODO: plugar MaintenanceRequest e maintenanceService.Register(...)
            Console.WriteLine("Comando maintenance ainda não implementado.");
            return 0;
        });

        return maintenanceCommand;
    }
}