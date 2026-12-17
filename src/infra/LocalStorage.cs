using RoadProfit.Domain;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Runtime.CompilerServices;

namespace RoadProfit.Infrastructure;

public class LocalStorage(AppPaths paths, FileLogger logger)
{
    private readonly JsonSerializerOptions _writeOptions = new()
    { WriteIndented = true };
    private readonly JsonSerializerOptions _appendOptions = new()
    { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
      WriteIndented = false };

    public bool HasActiveShift() 
        => File.Exists(paths.ActiveShiftPath);

    public ErrorOr<Success> Save(AppState state, [CallerMemberName] string caller = "")
        => WriteJsonAtomic(paths.BaseDataDir, paths.AppStatePath, state, caller);

    public ErrorOr<Success> Save(ActiveShift shift, [CallerMemberName] string caller = "")
        => WriteJsonAtomic(paths.BaseDataDir, paths.ActiveShiftPath, shift, caller);

    public ErrorOr<Success> Save(WorkShift shift, [CallerMemberName] string caller = "")
        => AppendJsonLine(paths.ShiftsPath, shift, caller);

    public ErrorOr<Success> Save(Refuel refuel, [CallerMemberName] string caller = "")
        => AppendJsonLine(paths.RefuelsPath, refuel, caller);

    public ErrorOr<Success> Save(Maintenance maintenance, [CallerMemberName] string caller = "")
        => AppendJsonLine(paths.MaintenancesPath, maintenance, caller);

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
        catch (IOException ex)
        { return Error.Operational($"Falha ao deletar turno ativo.\n{ex.Message}"); }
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
        catch (IOException ex)
            { return Error.Operational($"{context}\n{ex.Message}"); }

        catch (JsonException ex) 
        {
            logger.LogError(context, ex, jsonString);
            return Error.Critical($"Falha critica de desserialização.\n{context}\n{ex.Message}"); 
        }
    }

    // Escritor generico Json temporario
    private ErrorOr<Success> WriteJsonAtomic<TValue>(string baseDirectory, string path, TValue obj, string context)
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
            return Error.Critical($"Falha critica de serialização.\n{context}\n{ex.Message}"); 
        }

        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            { return Error.Operational($"{context}\n{ex.Message}"); }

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
            return Error.Critical($"Falha critica de serialização.\n{context}\n{ex.Message}");
        }
        catch (IOException ex)
        { return Error.Operational($"{context}\n{ex.Message}"); }
    }
}

