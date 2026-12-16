using TaskTracker.Algorithms;
using TaskTracker.Exceptions;
using TaskTracker.Interfaces;
using TaskTracker.Models;
using TaskTracker.Reports;
using TaskTracker.Sorting;

namespace TaskTracker.Services;

/// <summary>
/// All the business logic of the tracker: creating, updating, searching,
/// sorting, reporting, loading and saving tasks.
/// It only depends on interfaces, which are passed in through the constructor
/// (dependency injection). That is what lets the unit tests swap the real
/// file storage and logger for in-memory fakes, and fix "today" to a set date.
/// </summary>
public sealed class TaskService
{
    public const string IdPrefix = "TSK-";

    private readonly IRepository<TaskItem> _repository;
    private readonly IDataStore<TaskItem> _dataStore;
    private readonly IAppLogger _logger;
    private readonly ITaskItemFactory _factory;
    private readonly Func<DateTime> _clock;
    private int _nextIdNumber = 1;

    public TaskService(IRepository<TaskItem> repository, IDataStore<TaskItem> dataStore,
                       IAppLogger logger, ITaskItemFactory factory, Func<DateTime>? clock = null)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _dataStore = dataStore ?? throw new ArgumentNullException(nameof(dataStore));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _clock = clock ?? (() => DateTime.Now);
    }

    /// <summary>When true (the default), every change is saved to file straight away.</summary>
    public bool AutoSave { get; set; } = true;

    public int Count => _repository.Count;
    public DateTime Today => _clock().Date;
    public string DataLocation => _dataStore.Location;

    /// <summary>A problem found by the last load (e.g. a corrupt file), or null.</summary>
    public string? LoadProblem => _dataStore.LastLoadProblem;

    /// <summary>How many records the last LoadTasks() skipped because they were invalid or duplicated.</summary>
    public int LastLoadSkipped { get; private set; }

    // ------------------------------------------------------------------ persistence

    /// <summary>Replaces the tasks in memory with the ones in the data file.</summary>
    public int LoadTasks()
    {
        IReadOnlyList<TaskItem> loaded = _dataStore.Load();   // throws before anything is cleared
        _repository.Clear();
        int skipped = 0;

        foreach (TaskItem task in loaded)
        {
            if (!task.IsValid(out string reason))
            {
                skipped++;
                _logger.Warning($"Skipped invalid task '{task.Id}' while loading: {reason}.");
                continue;
            }
            if (_repository.Exists(task.Id))
            {
                skipped++;
                _logger.Warning($"Skipped duplicate task ID '{task.Id}' while loading.");
                continue;
            }
            _repository.Add(task);
        }

        _nextIdNumber = HighestIdNumber() + 1;
        LastLoadSkipped = skipped;
        _logger.Info($"Loaded {_repository.Count} task(s) from '{_dataStore.Location}' ({skipped} skipped).");
        return _repository.Count;
    }

    public void SaveTasks()
    {
        _dataStore.Save(_repository.GetAll());
        _logger.Info($"Saved {_repository.Count} task(s) to '{_dataStore.Location}'.");
    }

    // ------------------------------------------------------------------ create / update / delete

    /// <summary>Creates a task with the next free ID (TSK-0001, TSK-0002, ...).</summary>
    public TaskItem CreateTask(TaskDraft draft)
    {
        ArgumentNullException.ThrowIfNull(draft);
        if (draft.DueDate.Date < Today)
            throw new ArgumentException("The due date cannot be in the past.", nameof(draft));

        TaskItem task = _factory.Create(GenerateNextId(), draft, _clock());
        _repository.Add(task);
        _logger.Info($"Created {task.TypeLabel.ToLowerInvariant()} {task.Id} '{task.Title}' " +
                     $"(priority {task.Priority}, due {task.DueDate:yyyy-MM-dd}, assignee {task.Assignee}).");
        SaveIfAutoSave();
        return task;
    }

    /// <summary>Adds a task that already has an ID. Rejects duplicate IDs.</summary>
    public void AddTask(TaskItem task)
    {
        ArgumentNullException.ThrowIfNull(task);
        if (_repository.Exists(task.Id))
        {
            _logger.Warning($"Rejected duplicate task ID '{task.Id}'.");
            throw new DuplicateIdException(task.Id);
        }

        _repository.Add(task);
        _nextIdNumber = Math.Max(_nextIdNumber, HighestIdNumber() + 1);
        _logger.Info($"Added task {task.Id} '{task.Title}'.");
        SaveIfAutoSave();
    }

    public void UpdateStatus(string id, WorkStatus newStatus)
    {
        TaskItem task = GetById(id);
        WorkStatus oldStatus = task.Status;
        task.ChangeStatus(newStatus, _clock());
        _logger.Info($"Status of {task.Id} changed from '{oldStatus.ToDisplayString()}' to '{newStatus.ToDisplayString()}'.");
        SaveIfAutoSave();
    }

    /// <summary>Edits a task. Null arguments keep the current value.</summary>
    public void UpdateDetails(string id, string? title = null, string? description = null,
                              DateTime? dueDate = null, Priority? priority = null, string? assignee = null)
    {
        TaskItem task = GetById(id);
        task.UpdateDetails(title, description, dueDate, priority, assignee);
        _logger.Info($"Updated details of {task.Id} '{task.Title}'.");
        SaveIfAutoSave();
    }

    public void DeleteTask(string id)
    {
        TaskItem task = GetById(id);
        _repository.Remove(task.Id);
        _logger.Info($"Deleted task {task.Id} '{task.Title}'.");
        SaveIfAutoSave();
    }

    // ------------------------------------------------------------------ search

    public IReadOnlyList<TaskItem> GetAllTasks() => _repository.GetAll();

    /// <summary>
    /// Finds a task by ID with a binary search: the tasks are merge-sorted by ID,
    /// then the sorted list is halved until the ID is found.
    /// </summary>
    public TaskItem? FindById(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;

        List<TaskItem> sortedById = SortingAlgorithms.MergeSort(_repository.GetAll(), TaskComparisons.ById);
        int index = SearchAlgorithms.BinarySearch(sortedById, id.Trim(), t => t.Id, StringComparer.OrdinalIgnoreCase);
        return index >= 0 ? sortedById[index] : null;
    }

    public TaskItem GetById(string id) =>
        FindById(id) ?? throw new TaskNotFoundException(id?.Trim() ?? string.Empty);

    /// <summary>Linear search for a word in the title, description or assignee (case-insensitive).</summary>
    public List<TaskItem> SearchByKeyword(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            throw new ArgumentException("Enter a word to search for.", nameof(keyword));

        string term = keyword.Trim();
        return SearchAlgorithms.LinearSearch(_repository.GetAll(), t =>
            t.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            t.Description.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            t.Assignee.Contains(term, StringComparison.OrdinalIgnoreCase));
    }

    public List<TaskItem> FilterByAssignee(string assignee)
    {
        if (string.IsNullOrWhiteSpace(assignee))
            throw new ArgumentException("Enter an assignee name.", nameof(assignee));

        string name = assignee.Trim();
        return SearchAlgorithms.LinearSearch(_repository.GetAll(),
            t => t.Assignee.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public List<TaskItem> FilterByStatus(WorkStatus status) =>
        SearchAlgorithms.LinearSearch(_repository.GetAll(), t => t.Status == status);

    // ------------------------------------------------------------------ sort and report

    public List<TaskItem> GetSortedTasks(ISortStrategy<TaskItem> strategy)
    {
        ArgumentNullException.ThrowIfNull(strategy);
        _logger.Info($"Sorted tasks by {strategy.Name} using {strategy.AlgorithmName}.");
        return strategy.Sort(_repository.GetAll());
    }

    public List<TaskItem> GetOverdueTasks()
    {
        DateTime today = Today;
        List<TaskItem> overdue = SearchAlgorithms.LinearSearch(_repository.GetAll(), t => t.IsOverdue(today));
        return SortingAlgorithms.MergeSort(overdue, TaskComparisons.ByDueDate);
    }

    public List<TaskItem> GetUpcomingTasks(int days)
    {
        if (days < 0)
            throw new ArgumentOutOfRangeException(nameof(days), days, "Days must be zero or more.");

        DateTime today = Today;
        List<TaskItem> upcoming = SearchAlgorithms.LinearSearch(_repository.GetAll(), t => t.IsDueWithin(today, days));
        return SortingAlgorithms.MergeSort(upcoming, TaskComparisons.ByDueDate);
    }

    public TaskReport BuildReport(int upcomingDays)
    {
        IReadOnlyList<TaskItem> all = _repository.GetAll();
        var counts = Enum.GetValues<WorkStatus>()
                         .ToDictionary(status => status, status => all.Count(t => t.Status == status));

        return new TaskReport(_clock(), Today, upcomingDays, all.Count,
                              GetOverdueTasks(), GetUpcomingTasks(upcomingDays), counts);
    }

    /// <summary>Builds a report and writes it with the given exporter. Returns the file path.</summary>
    public string ExportReport(IReportExporter exporter, string directory, int upcomingDays)
    {
        ArgumentNullException.ThrowIfNull(exporter);
        TaskReport report = BuildReport(upcomingDays);
        string path = Path.Combine(directory,
            $"task_report_{report.GeneratedAt:yyyyMMdd_HHmmss}.{exporter.FileExtension}");

        try
        {
            Directory.CreateDirectory(directory);
            exporter.Export(report, path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.Error($"Could not write {exporter.FormatName} report to '{path}': {ex.Message}");
            throw new DataStoreException($"Could not write the report: {ex.Message}", ex);
        }

        _logger.Info($"Exported {exporter.FormatName} report to '{path}' " +
                     $"({report.Overdue.Count} overdue, {report.Upcoming.Count} upcoming).");
        return path;
    }

    // ------------------------------------------------------------------ helpers

    private void SaveIfAutoSave()
    {
        if (AutoSave)
            SaveTasks();
    }

    private string GenerateNextId()
    {
        string id;
        do
        {
            id = $"{IdPrefix}{_nextIdNumber++:D4}";
        } while (_repository.Exists(id));
        return id;
    }

    private int HighestIdNumber()
    {
        int highest = 0;
        foreach (TaskItem task in _repository.GetAll())
        {
            if (task.Id.StartsWith(IdPrefix, StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(task.Id.AsSpan(IdPrefix.Length), out int number) &&
                number > highest)
            {
                highest = number;
            }
        }
        return highest;
    }
}
