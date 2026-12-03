namespace RoadProfitApp.CLI.Infrastructure;

public class AppPaths
{
    public readonly string BaseDataDir;
    public readonly string ActiveShiftPath;
    public readonly string AppStatePath;
    public readonly string ShiftsPath;
    public readonly string LogFilePath;
    public readonly string RefuelsPath;
    public readonly string MaintenancesPath;

    public AppPaths(string? customDataDir = null)
    {
        BaseDataDir = customDataDir ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RoadProfitData");
        ActiveShiftPath = Path.Combine(BaseDataDir, "active_shift.json");
        AppStatePath = Path.Combine(BaseDataDir, "state.json");
        ShiftsPath = Path.Combine(BaseDataDir, "shifts.jsonl");
        LogFilePath = Path.Combine(BaseDataDir, "logs.jsonl");
        RefuelsPath = Path.Combine(BaseDataDir, "refuels.jsonl");
        MaintenancesPath = Path.Combine(BaseDataDir, "maintenances.jsonl");

        Directory.CreateDirectory(BaseDataDir);
    }
}
