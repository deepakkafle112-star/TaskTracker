namespace TaskTracker;

/// <summary>
/// Where the app keeps its files.
/// Data is stored in a "Data" folder next to TaskTracker.sln (e.g. TaskTrackerSolution/Data),
/// NOT inside bin/, because bin/ is build output: a Clean or Rebuild in the IDE
/// can wipe it and the saved tasks would be lost. Keeping the file outside the
/// build output means tasks persist between runs and rebuilds.
/// If no solution file is found (e.g. the published exe is run on its own),
/// it falls back to a Data folder next to the executable.
/// </summary>
public static class AppPaths
{
    private const string SolutionFileName = "TaskTracker.sln";

    private static readonly Lazy<string> LazyRoot = new(FindRootDirectory);

    /// <summary>The folder that holds Data/ and Reports/.</summary>
    public static string RootDirectory => LazyRoot.Value;

    public static string DataDirectory => Path.Combine(RootDirectory, "Data");
    public static string ReportsDirectory => Path.Combine(RootDirectory, "Reports");
    public static string TasksFile => Path.Combine(DataDirectory, "tasks.json");
    public static string LogFile => Path.Combine(DataDirectory, "activity_log.txt");

    /// <summary>Walks up from the executable's folder until it finds the solution file.</summary>
    private static string FindRootDirectory()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, SolutionFileName)))
                return directory.FullName;
            directory = directory.Parent;
        }
        return AppContext.BaseDirectory;
    }
}
