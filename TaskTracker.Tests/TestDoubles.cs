using TaskTracker.Factories;
using TaskTracker.Interfaces;
using TaskTracker.Logging;
using TaskTracker.Models;
using TaskTracker.Persistence;
using TaskTracker.Services;

namespace TaskTracker.Tests;

/// <summary>Logger that keeps messages in a list so tests can check what was logged.</summary>
public sealed class InMemoryLogger : IAppLogger
{
    public List<(LogLevel Level, string Message)> Entries { get; } = new();

    public void Log(LogLevel level, string message) => Entries.Add((level, message));
}

/// <summary>Data store that keeps items in memory instead of a file.</summary>
public sealed class InMemoryDataStore<T> : IDataStore<T>
{
    public List<T> Items { get; } = new();
    public int SaveCount { get; private set; }
    public string Location => "memory";
    public string? LastLoadProblem => null;

    public IReadOnlyList<T> Load() => Items.ToList();

    public void Save(IEnumerable<T> items)
    {
        Items.Clear();
        Items.AddRange(items);
        SaveCount++;
    }
}

/// <summary>Builds a TaskService with fakes and a fixed "today", so tests give the same result every day.</summary>
public static class TestSetup
{
    public static readonly DateTime Today = new(2026, 3, 10, 9, 0, 0);

    public static TaskService CreateService(out InMemoryDataStore<TaskItem> store, out InMemoryLogger logger)
    {
        store = new InMemoryDataStore<TaskItem>();
        logger = new InMemoryLogger();
        return new TaskService(new InMemoryRepository<TaskItem>(), store, logger, new TaskItemFactory(), () => Today);
    }

    public static TaskService CreateService() => CreateService(out _, out _);

    public static TaskDraft Draft(string title = "Write tests", int dueInDays = 5,
                                  Priority priority = Priority.Medium, TaskKind kind = TaskKind.Standard,
                                  string assignee = "Alice") =>
        new(kind, title, "description", Today.Date.AddDays(dueInDays), priority, assignee);

    public static StandardTask Task(string id, int dueInDays, Priority priority = Priority.Medium, string title = "Task") =>
        new(id, title, "", Today.Date.AddDays(dueInDays), priority, "Bob", Today.AddDays(-30));
}
