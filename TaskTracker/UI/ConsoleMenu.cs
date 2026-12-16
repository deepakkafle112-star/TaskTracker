using TaskTracker.Exceptions;
using TaskTracker.Interfaces;
using TaskTracker.Models;
using TaskTracker.Services;

namespace TaskTracker.UI;

/// <summary>
/// The console user interface. It only reads input and shows output;
/// all the real work is done by <see cref="TaskService"/>.
/// </summary>
public sealed class ConsoleMenu
{
    private readonly TaskService _service;
    private readonly IAppLogger _logger;
    private readonly List<MenuCommand> _commands;
    private bool _running;

    public ConsoleMenu(TaskService service, IAppLogger logger)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        _commands = new List<MenuCommand>
        {
            new("1", "View all tasks", ViewAllTasks),
            new("2", "Create a task", CreateTask),
            new("3", "Update task status", UpdateStatus),
            new("4", "Edit task details", EditTask),
            new("5", "Delete a task", DeleteTask),
            new("6", "Save now", SaveNow),
            new("7", "Reload from file", Reload),
            new("0", "Exit", () => _running = false, PauseAfter: false)
        };
    }

    public void Run()
    {
        _logger.Info("Application started.");
        _running = true;
        RunSafely(StartUp, "start-up");

        while (_running)
        {
            ShowMenu();
            string choice;
            try
            {
                choice = ConsoleInput.ReadLine();
            }
            catch (EndOfInputException)
            {
                break;
            }

            MenuCommand? command = _commands.FirstOrDefault(c => c.Key == choice);
            if (command is null)
            {
                ConsoleUi.Error($"'{choice}' is not a menu option. Please enter one of the numbers shown.");
                continue;
            }

            bool succeeded = RunSafely(command.Execute, command.Label);
            if (succeeded is false || (_running && command.PauseAfter))
                RunSafely(ConsoleInput.Pause, "pause");
        }

        ShutDown();
    }

    /// <summary>
    /// Runs one action and turns any exception into a friendly message,
    /// so a single bad input or file problem never crashes the application.
    /// </summary>
    private bool RunSafely(Action action, string actionName)
    {
        try
        {
            action();
            return true;
        }
        catch (EndOfInputException)
        {
            _running = false;
        }
        catch (TaskTrackerException ex)          // not found, duplicate ID, file errors
        {
            ConsoleUi.Error(ex.Message);
            _logger.Warning($"{actionName}: {ex.Message}");
        }
        catch (ArgumentException ex)             // validation, e.g. empty title or past due date
        {
            string message = ex.ParamName is null ? ex.Message : ex.Message.Replace($" (Parameter '{ex.ParamName}')", "");
            ConsoleUi.Error(message);
            _logger.Warning($"{actionName}: invalid input - {message}");
        }
        catch (InvalidOperationException ex)     // e.g. setting a status the task already has
        {
            ConsoleUi.Error(ex.Message);
        }
        catch (Exception ex)                     // anything unexpected: log the full detail
        {
            ConsoleUi.Error($"Something went wrong: {ex.Message}");
            _logger.Error($"Unexpected error during {actionName}: {ex}");
        }
        return false;
    }

    private void ShowMenu()
    {
        ConsoleUi.Heading($"TASK & PROJECT TRACKER  ({_service.Count} tasks, today {_service.Today:yyyy-MM-dd})");
        foreach (MenuCommand command in _commands)
            Console.WriteLine($"  {command.Key,2}. {command.Label}");
        Console.Write("Choose an option: ");
    }

    // ------------------------------------------------------------------ start and stop

    private void StartUp()
    {
        try
        {
            int count = _service.LoadTasks();
            ConsoleUi.Success($"Loaded {count} task(s) from {_service.DataLocation}");
            if (_service.LoadProblem is not null)
                ConsoleUi.Warning(_service.LoadProblem);
            if (_service.LastLoadSkipped > 0)
                ConsoleUi.Warning($"{_service.LastLoadSkipped} invalid record(s) were skipped. See the log file.");
        }
        catch (DataStoreException ex)
        {
            // We could not read the file. Do not auto-save, or we would overwrite it.
            _service.AutoSave = false;
            ConsoleUi.Error($"{ex.Message} Auto-save is off so the file is not overwritten.");
            return;
        }

        if (_service.Count == 0 && _service.LoadProblem is null)
            Console.WriteLine("No saved tasks yet. Tasks you create are saved automatically and loaded next time.");
    }

    private void ShutDown()
    {
        if (_service.AutoSave)
            RunSafely(_service.SaveTasks, "save on exit");
        _logger.Info("Application closed.");
        Console.WriteLine();
        Console.WriteLine("Goodbye!");
    }

    // ------------------------------------------------------------------ menu actions

    private void ViewAllTasks()
    {
        ConsoleUi.Heading("All tasks");
        ConsoleUi.PrintTaskTable(_service.GetAllTasks(), _service.Today);
    }

    private void CreateTask()
    {
        ConsoleUi.Heading("Create a task");
        TaskKind kind = ConsoleInput.ReadEnum<TaskKind>("Type of task");
        string title = ConsoleInput.ReadRequired("Title", TaskItem.MaxTitleLength);
        string description = ConsoleInput.ReadOptional("Description (optional)") ?? string.Empty;
        DateTime dueDate = ConsoleInput.ReadDate("Due date", _service.Today);
        Priority priority = ConsoleInput.ReadEnum<Priority>("Priority");
        string assignee = ConsoleInput.ReadOptional("Assignee (Enter = Unassigned)") ?? TaskItem.DefaultAssignee;

        int severity = kind == TaskKind.Bug
            ? ConsoleInput.ReadInt("Severity", BugTask.MinSeverity, BugTask.MaxSeverity, 3) : 3;
        int storyPoints = kind == TaskKind.Feature
            ? ConsoleInput.ReadInt("Story points", FeatureTask.MinStoryPoints, FeatureTask.MaxStoryPoints, 3) : 3;

        var draft = new TaskDraft(kind, title, description, dueDate, priority, assignee, severity, storyPoints);
        TaskItem task = _service.CreateTask(draft);
        ConsoleUi.Success($"Created {task.Id}.");
        ConsoleUi.PrintTaskDetails(task, _service.Today);
    }

    private void UpdateStatus()
    {
        ConsoleUi.Heading("Update task status");
        TaskItem task = _service.GetById(ConsoleInput.ReadRequired("Task ID"));
        Console.WriteLine($"{task.Id} '{task.Title}' is currently '{task.Status.ToDisplayString()}'.");
        WorkStatus status = ConsoleInput.ReadEnum<WorkStatus>("New status", s => s.ToDisplayString());
        _service.UpdateStatus(task.Id, status);
        ConsoleUi.Success($"{task.Id} is now '{status.ToDisplayString()}'.");
    }

    private void EditTask()
    {
        ConsoleUi.Heading("Edit task details");
        TaskItem task = _service.GetById(ConsoleInput.ReadRequired("Task ID"));
        ConsoleUi.PrintTaskDetails(task, _service.Today);
        Console.WriteLine("Press Enter on any field to keep its current value.");

        string? title = ConsoleInput.ReadOptional("New title");
        string? description = ConsoleInput.ReadOptional("New description");
        DateTime? dueDate = ConsoleInput.ReadOptionalDate("New due date", _service.Today);
        Priority? priority = ConsoleInput.ReadOptionalEnum<Priority>("New priority");
        string? assignee = ConsoleInput.ReadOptional("New assignee");

        _service.UpdateDetails(task.Id, title, description, dueDate, priority, assignee);
        ConsoleUi.Success($"{task.Id} updated.");
    }

    private void DeleteTask()
    {
        ConsoleUi.Heading("Delete a task");
        TaskItem task = _service.GetById(ConsoleInput.ReadRequired("Task ID"));
        if (!ConsoleInput.Confirm($"Delete {task.Id} '{task.Title}'? This cannot be undone"))
        {
            ConsoleUi.Warning("Nothing was deleted.");
            return;
        }
        _service.DeleteTask(task.Id);
        ConsoleUi.Success($"{task.Id} deleted.");
    }

    private void SaveNow()
    {
        _service.SaveTasks();
        _service.AutoSave = true;
        ConsoleUi.Success($"Saved {_service.Count} task(s) to {_service.DataLocation}");
    }

    private void Reload()
    {
        int count = _service.LoadTasks();
        _service.AutoSave = true;
        ConsoleUi.Success($"Reloaded {count} task(s) from {_service.DataLocation}");
        if (_service.LoadProblem is not null)
            ConsoleUi.Warning(_service.LoadProblem);
        if (_service.LastLoadSkipped > 0)
            ConsoleUi.Warning($"{_service.LastLoadSkipped} invalid record(s) were skipped. See the log file.");
    }
}
