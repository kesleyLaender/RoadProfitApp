
using RoadProfitApp.CLI.Application;
using RoadProfitApp.CLI.Domain;
using System.Globalization;

namespace RoadProfitApp.CLI.Commands;

public class Helpers
{
    public static decimal ReadDecimal(string message)
    {
        while (true)
        {
            Console.WriteLine(message);
            var normalized = Console.ReadLine()?.Replace(',', '.');

            if (decimal.TryParse(normalized, CultureInfo.InvariantCulture, out var value) && value > 0)
                return value;

            Console.WriteLine("Valor invalido! Informe apenas numeros maiores que zero.");
        }
    }

    public static int ReadInt(string message)
    {
        while(true)
        {
            Console.WriteLine(message);
            var normalized = Console.ReadLine();

            if (int.TryParse(normalized, out var value) && value > 0)
                return value;

            Console.WriteLine("Valor invalido! Informe apenas numeros maiores que zero");
        }
    }

    public static int? ReadOptionalInt(string message)
    {
        while(true)
        {
            Console.WriteLine(message);
            var normalized = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(normalized))
                return null;

            if (int.TryParse(normalized, out var value) && value > 0)
                return value;

            Console.WriteLine("Valor invalido! Informe apenas numeros maiores que zero ou pressione [enter]");
        }
    }

    public static int HandleResult(ErrorOr<Response> result, string successMessage)
    {
        if (result.IsFail(out var errors, out var response))
        {
			var blockingErrors = errors.Where(e => e.Type is not ErrorType.Confirmation).ToList();
			var confirmations = errors.Where(e => e.Type is ErrorType.Confirmation).ToList();

			if(blockingErrors.Count > 0)
			{
				Console.ForegroundColor = ConsoleColor.Red;
				foreach (var err in blockingErrors)
				{
					Console.Error.WriteLine($"[ERRO] {err.Message}");
				}
				Console.ResetColor();
			}

			if(confirmations.Count > 0)
			{
            	Console.ForegroundColor = ConsoleColor.DarkYellow;
            	foreach (var err in confirmations)
            	{
                	Console.Error.WriteLine($"[ERRO] {err.Message}");
            	}
            	Console.ResetColor();
            	Console.WriteLine("Utilize [--force/-f] para confirmar os erros em amarelo");
            }
            return 1;
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(successMessage);
        Console.ResetColor();

        if (response.Warnings.Count > 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            foreach (var warning in response.Warnings)
                Console.WriteLine($"[AVISO] {warning}");
            Console.ResetColor();
        }
        return 0;
    }

    public static FuelType ReadFuelType()
    {
        while (true)
        {
            Console.WriteLine("Tipo de combustivel");
            Console.WriteLine("[1]Etanol");
            Console.WriteLine("[2]Gasolina");
            var input = Console.ReadLine()?.Trim();
    
            if(input is "1")
                return FuelType.Ethanol;

            if(input is "2")
                return FuelType.Gasoline;

            Console.WriteLine("Opção inválida");
        }
    }

    public static MaintenanceType ReadMaintenanceType()
    {
        while(true)
        {
            Console.WriteLine("Tipo da manutenção");
            Console.WriteLine("[1]Preventivo");
            Console.WriteLine("[2]Corretivo");
            var input = Console.ReadLine()?.Trim();

            if(input is "1")
                return MaintenanceType.Preventive;

            if(input is "2")
                return MaintenanceType.Corrective;

            Console.WriteLine("Opção inválida!");
        }
    }
}


