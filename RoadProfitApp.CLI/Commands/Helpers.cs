using RoadProfitApp.CLI.Application;
using System.CommandLine.Parsing;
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
            Console.ForegroundColor = ConsoleColor.Red;
            foreach (var err in errors)
                Console.Error.WriteLine($"[ERRO] {err.Message}");
            Console.ResetColor();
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
}


