using RoadProfitApp.CLI.Application;
using System.CommandLine;

namespace RoadProfitApp.CLI.Commands;

internal class ShiftCommands
{
    public static Command Build(ShiftServices shiftService)
    {
        var shiftCommand = new Command("shift", "Gerencia turnos de trabalho.");

        shiftCommand.Subcommands.Add(BuildOpenCommand(shiftService));
shiftCommand.Subcommands.Add(BuildCloseCommand(shiftService));

        return shiftCommand;
    }

    private static Command BuildOpenCommand(ShiftServices shiftService)
    {
        var odometerOption = new Option<int>("--odometer", "-o")
        {
            Description = "Odômetro atual do veículo em km",
            Required = true
        };

        var minutesAgoOption = new Option<int?>("--minutes-ago", "-m")
        {
            Description = "Há quantos minutos o turno começou (opcional)"
        };

        var forceOption = new Option<bool>("--force", "-f")
        {
            Description = "Força a abertura ignorando avisos"
        };

        var openCommand = new Command("open", "Abre um novo turno de trabalho")
        {
            odometerOption,
            minutesAgoOption,
            forceOption
        };

        openCommand.SetAction(parseResult =>
        {
            var request = new OpenShiftRequest(
                RegisteredAt: DateTime.Now,
                MinutesAgo: parseResult.GetValue(minutesAgoOption),
                Odometer: parseResult.GetValue(odometerOption),
                IsConfirmed: parseResult.GetValue(forceOption));

            return Helpers.HandleResult(shiftService.Open(request), "Turno aberto com sucesso");
            
        });

        return openCommand;
    }

    private static Command BuildCloseCommand(ShiftServices shiftService)
    {
        var odometerOption = new Option<int>("--odometer", "-o")
        {
            Description = "Odômetro final do veículo em km",
            Required = true
        };

        var revenueOption = new Option<decimal>("--revenue", "-r")
        {
            Description = "Faturamento bruto do turno",
            Required = true,
            CustomParser = Helpers.ParseDecimal
        };

        var minutesAgoOption = new Option<int?>("--minutes-ago", "-m")
        {
            Description = "Há quantos minutos o turno encerrou (opcional)"
        };

        var forceOption = new Option<bool>("--force", "-f")
        {
            Description = "Força o fechamento ignorando avisos"
        };

        var closeCommand = new Command("close", "Encerra o turno de trabalho atual")
    {
        odometerOption,
        revenueOption,
        minutesAgoOption,
        forceOption
    };

        closeCommand.SetAction(parseResult =>
        {
            var request = new CloseShiftRequest(
                RegisteredAt: DateTime.Now,
                MinutesAgo: parseResult.GetValue(minutesAgoOption),
                Odometer: parseResult.GetValue(odometerOption),
                Revenue: parseResult.GetValue(revenueOption),
                IsConfirmed: parseResult.GetValue(forceOption));

            return Helpers.HandleResult(shiftService.Close(request), "Turno encerrado com sucesso.");
        });

        return closeCommand;
    }

    
}
