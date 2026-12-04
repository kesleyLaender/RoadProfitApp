using RoadProfitApp.CLI.Application;
using System.CommandLine.Parsing;
using System.Globalization;

namespace RoadProfitApp.CLI.Commands;

public class Helpers
{
    public static decimal ParseDecimal(ArgumentResult result)
    {
        var token = result.Tokens.SingleOrDefault()?.Value;
        var normalized = token?.Replace(',', '.');

        if (decimal.TryParse(normalized, CultureInfo.InvariantCulture, out var value))
            return value;

        result.AddError($"Valor inválido: '{token}'.");
        return 0m;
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


