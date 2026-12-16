using TaskTracker.Factories;
using TaskTracker.Interfaces;
using TaskTracker.Logging;
using TaskTracker.Models;
using TaskTracker.Persistence;
using TaskTracker.Services;
using TaskTracker.UI;

namespace TaskTracker;

/// <summary>
/// Composition root: the one place that creates the concrete classes and
/// connects them. Everything else depends only on interfaces.
/// </summary>
public static class AppBootstrapper
{
    public static ConsoleMenu Build()
    {
        IAppLogger logger = FileLogger.Instance;
        IRepository<TaskItem> repository = new InMemoryRepository<TaskItem>();
        IDataStore<TaskItem> dataStore = new JsonFileDataStore<TaskItem>(AppPaths.TasksFile, logger);
        ITaskItemFactory factory = new TaskItemFactory();

        var service = new TaskService(repository, dataStore, logger, factory);

        return new ConsoleMenu(service, logger);
    }
}
