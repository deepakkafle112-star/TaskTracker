using TaskTracker.Logging;

namespace TaskTracker.Interfaces;

/// <summary>Writes audit/log messages. The app uses a TXT file logger; tests use an in-memory one.</summary>
public interface IAppLogger
{
    void Log(LogLevel level, string message);
}

/// <summary>Shortcut methods so callers can write logger.Info("...").</summary>
public static class AppLoggerExtensions
{
    public static void Info(this IAppLogger logger, string message) => logger.Log(LogLevel.Info, message);
    public static void Warning(this IAppLogger logger, string message) => logger.Log(LogLevel.Warning, message);
    public static void Error(this IAppLogger logger, string message) => logger.Log(LogLevel.Error, message);
}
