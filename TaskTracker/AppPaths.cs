namespace TaskTracker;

/// <summary>
/// Where the app keeps its files. Everything lives next to the executable
/// (e.g. bin/Debug/net8.0/Data), so the app works from any working directory.
/// </summary>
public static class AppPaths
{
    public static string DataDirectory => Path.Combine(AppContext.BaseDirectory, "Data");
    public static string ReportsDirectory => Path.Combine(AppContext.BaseDirectory, "Reports");
    public static string TasksFile => Path.Combine(DataDirectory, "tasks.json");
    public static string LogFile => Path.Combine(DataDirectory, "activity_log.txt");
}
