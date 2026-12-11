namespace TaskTracker.Models;

/// <summary>The workflow state of a task.</summary>
public enum WorkStatus
{
    ToDo = 0,
    InProgress = 1,
    Done = 2
}

/// <summary>Helpers for showing a <see cref="WorkStatus"/> to the user.</summary>
public static class WorkStatusExtensions
{
    /// <summary>Returns a readable name, e.g. "In progress" instead of "InProgress".</summary>
    public static string ToDisplayString(this WorkStatus status) => status switch
    {
        WorkStatus.ToDo => "To-do",
        WorkStatus.InProgress => "In progress",
        WorkStatus.Done => "Done",
        _ => status.ToString()
    };
}
