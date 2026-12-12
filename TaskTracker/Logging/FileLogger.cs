using TaskTracker.Interfaces;

namespace TaskTracker.Logging;

/// <summary>
/// Appends timestamped lines to a TXT log file.
/// Singleton pattern: the whole app shares one instance (FileLogger.Instance),
/// so every class writes to the same file and the lock keeps lines from mixing.
/// Lazy&lt;T&gt; makes creating the instance thread-safe.
/// </summary>
public sealed class FileLogger : IAppLogger
{
    private static readonly Lazy<FileLogger> LazyInstance = new(() => new FileLogger(AppPaths.LogFile));

    private readonly object _writeLock = new();

    private FileLogger(string logFilePath)
    {
        LogFilePath = logFilePath;
    }

    public static FileLogger Instance => LazyInstance.Value;

    public string LogFilePath { get; }

    public void Log(LogLevel level, string message)
    {
        string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level.ToString().ToUpperInvariant(),-7}] {message}";

        lock (_writeLock)
        {
            try
            {
                string? directory = Path.GetDirectoryName(LogFilePath);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                File.AppendAllText(LogFilePath, line + Environment.NewLine);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Logging must never crash the app: report it and carry on.
                Console.Error.WriteLine($"[Logger] Could not write to '{LogFilePath}': {ex.Message}");
            }
        }
    }
}
