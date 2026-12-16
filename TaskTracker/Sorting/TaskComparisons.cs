using TaskTracker.Models;

namespace TaskTracker.Sorting;

/// <summary>
/// Comparison methods for tasks. Each one ends with an ID tie-break, so the
/// order is always fully defined and every algorithm gives the same result.
/// </summary>
public static class TaskComparisons
{
    public static int ById(TaskItem a, TaskItem b) =>
        StringComparer.OrdinalIgnoreCase.Compare(a.Id, b.Id);

    /// <summary>Earliest due date first, then highest priority.</summary>
    public static int ByDueDate(TaskItem a, TaskItem b)
    {
        int result = a.DueDate.CompareTo(b.DueDate);
        if (result != 0) return result;
        result = b.Priority.CompareTo(a.Priority);
        return result != 0 ? result : ById(a, b);
    }

    /// <summary>Highest priority first, then earliest due date.</summary>
    public static int ByPriorityDescending(TaskItem a, TaskItem b)
    {
        int result = b.Priority.CompareTo(a.Priority);
        if (result != 0) return result;
        result = a.DueDate.CompareTo(b.DueDate);
        return result != 0 ? result : ById(a, b);
    }

    public static int ByTitle(TaskItem a, TaskItem b)
    {
        int result = StringComparer.OrdinalIgnoreCase.Compare(a.Title, b.Title);
        return result != 0 ? result : ById(a, b);
    }
}
