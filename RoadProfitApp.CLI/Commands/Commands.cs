using RoadProfitApp.CLI.Application;
using RoadProfitApp.CLI.Domain;
using System.CommandLine;

namespace RoadProfitApp.CLI.Commands;

public class Commands
{
    public static IEnumerable<Command> Build(
        ShiftServices shiftService,
        RefuelServices refuelService,
        MaintenanceServices maintenanceService,
        Option<bool> forceOption)
    {
        var shiftCommands = new Command("shift", "Gerencia turnos de trabalho.")
        {
            BuildOpenCommand(shiftService, forceOption),
            BuildCloseCommand(shiftService, forceOption)
        };

        
        var refuelCommand = BuildRefuelCommand(refuelService, forceOption);
        var maintenanceCommand = BuildMaintenanceCommand(maintenanceService, forceOption);
        
        return [shiftCommands,
        refuelCommand,
        maintenanceCommand];
    }

    private static Command BuildOpenCommand(ShiftServices shiftService, Option<bool> forceOption)
    {
        var openCommand = new Command("open", "Abre um novo turno de trabalho");
        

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

    private static Command BuildCloseCommand(ShiftServices shiftService, Option<bool> forceOption)
    {
        var closeCommand = new Command("close", "Encerra o turno de trabalho atual");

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

    private static Command BuildRefuelCommand(RefuelServices refuelService, Option<bool> forceOption)
    {
        var refuelCommand = new Command("refuel", "Registra um abastecimento");

        refuelCommand.SetAction(parseResult =>
        {
            var odometer = Helpers.ReadInt("Odometro atual: ");
            var liters = Helpers.ReadDecimal("Litros abastecidos: ");
            var totalCost = Helpers.ReadDecimal("Valor total: ");
            var fuelType = Helpers.ReadFuelType();
            var minutesAgo = Helpers.ReadOptionalInt("Quantos minutos atrasados [enter para agora]: ");

            RefuelRequest request = new(
                RegisteredAt: DateTime.Now,
                MinutesAgo: minutesAgo,
                Odometer: odometer,
                TotalCost: totalCost,
                Liters: liters,
                Type: fuelType,
                IsConfirmed: parseResult.GetValue(forceOption));

            return Helpers.HandleResult(refuelService.Register(request), "Abastecimento registrado com sucesso.");
        });

        return refuelCommand;
    }

    private static Command BuildMaintenanceCommand(MaintenanceServices maintenanceService, Option<bool> forceOption)
    {
        var maintenanceCommand = new Command("maint", "Registra uma manutenção");

        maintenanceCommand.SetAction(parseResult =>
        {
            var odometer = Helpers.ReadInt("Odometro atual: ");
            var totalCost = Helpers.ReadDecimal("Valor total pago: ");
            var type = Helpers.ReadMaintenanceType();
            var minutesAgo = Helpers.ReadOptionalInt("Minutos de Atraso [Enter para agora]: ");

            MaintenanceRequest request = new(
                MinutesAgo: minutesAgo,
                RegisteredAt: DateTime.Now,
                Odometer: odometer,
                TotalCost: totalCost,
                Type: type,
                IsConfirmed: parseResult.GetValue(forceOption)
            );
            
            return Helpers.HandleResult(maintenanceService.Register(request), "Manutenção registrada com sucesso.");
        });

        return maintenanceCommand;
    }
}