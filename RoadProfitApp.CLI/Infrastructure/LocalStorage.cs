using RoadProfitApp.CLI.Domain;
using System.Runtime.CompilerServices;

namespace RoadProfitApp.CLI.Infrastructure;

public class LocalStorage(AppPaths paths, FileLogger logger)
{
    private readonly JsonSerializerOptions _writeOptions = new()
    { WriteIndented = true };
    private readonly JsonSerializerOptions _appendOptions = new()
    { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
      WriteIndented = false };

    public bool HasActiveShift() 
        => File.Exists(paths.ActiveShiftPath);

    public ErrorOr<Success> Save(AppState state)
        => WriteJsonAtomic(paths.BaseDataDir, paths.AppStatePath, state);

    public ErrorOr<Success> Save(ActiveShift shift)
        => WriteJsonAtomic(paths.BaseDataDir, paths.ActiveShiftPath, shift);

    public ErrorOr<Success> Save(WorkShift shift)
        => AppendJsonLine(paths.ShiftsPath, shift);

    public ErrorOr<Success> Save(Refuel refuel)
        => AppendJsonLine(paths.RefuelsPath, refuel);

    public ErrorOr<Success> Save(Maintenance maintenance)
        => AppendJsonLine(paths.MaintenancesPath, maintenance);

    public ErrorOr<ActiveShift> GetActiveShift()
        => LoadJson<ActiveShift>(paths.ActiveShiftPath);

    public ErrorOr<AppState?> GetState()
    {
        if (File.Exists(paths.AppStatePath) is false)
            return (AppState?)null;

        if (LoadJson<AppState>(paths.AppStatePath)
            .IsFail(out var error, out var state))
            return error;

        return state;
    }
    public ErrorOr<Success> DeleteActiveShift()
    {
        try
        {
            File.Delete(paths.ActiveShiftPath);
            return Result.Success;
        }
        catch (IOException)
        { return Error.Operational("Falha ao deletar turno ativo."); }
    }

    // Leitor genérico Json temporario
    private ErrorOr<TValue> LoadJson<TValue>(string path, [CallerMemberName] string context = "")
    {
        string jsonString = string.Empty;
        try
        {
            jsonString = File.ReadAllText(path);
            TValue? obj = JsonSerializer.Deserialize<TValue>(jsonString);

            return obj is null
                ? throw new JsonException(
                    "O Arquivo JSON foi lido com sucesso, mas o conteudo desserializado resultou em nulo.")
                : obj;
        }
        catch (IOException)
            { return Error.Operational($"Falha de ambiente ao ler o arquivo. {context}"); }

        catch (JsonException ex) 
        {
            logger.LogError(context, ex, jsonString);
            return Error.Critical($"Falha critica de desserialização. {context}"); 
        }
    }

    // Escritor generico Json temporario
    private ErrorOr<Success> WriteJsonAtomic<TValue>(string baseDirectory, string path, TValue obj, [CallerMemberName] string context = "")
    {
        string fileTemp = Path.Combine(baseDirectory, Path.GetRandomFileName());
        try
        {
            string jsonString = JsonSerializer.Serialize(obj, _writeOptions);
            File.WriteAllText(fileTemp, jsonString);
            File.Move(fileTemp, path, overwrite: true);

            return Result.Success;
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            logger.LogError(context, ex, obj);
            return Error.Critical($"Falha critica de serialização. {context}"); 
        }

        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            { return Error.Operational($"Falha de ambiente ao salvar. {context}"); }

        finally { File.Delete(fileTemp); }
    }

    private ErrorOr<Success> AppendJsonLine<TValue>(string path, TValue obj, [CallerMemberName] string context = "")
    {

        try
        {
            string line = JsonSerializer.Serialize(obj, _appendOptions);
            File.AppendAllText(path, line + Environment.NewLine);
            return Result.Success;
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            logger.LogError(context, ex, obj);
            return Error.Critical($"Falha critica de serialização. {context}");
        }
        catch (IOException ex)
        { return Error.Operational($"Falha de ambiente ao salvar. {context}"); }
    }
}

