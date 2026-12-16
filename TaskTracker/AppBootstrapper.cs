using TaskTracker.Factories;
using TaskTracker.Interfaces;
using TaskTracker.Logging;
using TaskTracker.Models;
using TaskTracker.Persistence;
using TaskTracker.Reports;
using TaskTracker.Services;
using TaskTracker.Sorting;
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

        var sortStrategies = new List<ISortStrategy<TaskItem>>
        {
            new DueDateSortStrategy(),
            new PrioritySortStrategy(),
            new UrgencySortStrategy(() => service.Today),
            new TitleSortStrategy(),
            new BuiltInDueDateSortStrategy()
        };

        var exporters = new List<IReportExporter>
        {
            new CsvReportExporter(),
            new TextReportExporter()
        };

        return new ConsoleMenu(service, logger, sortStrategies, exporters, AppPaths.ReportsDirectory);
    }
}
