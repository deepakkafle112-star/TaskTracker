using TaskTracker.Algorithms;
using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Sorting;

/// <summary>Strategy: earliest deadline first, using the manual merge sort.</summary>
public sealed class DueDateSortStrategy : ISortStrategy<TaskItem>
{
    public string Name => "Due date (soonest first)";
    public string AlgorithmName => "Merge sort (manual)";
    public List<TaskItem> Sort(IReadOnlyList<TaskItem> items) =>
        SortingAlgorithms.MergeSort(items, TaskComparisons.ByDueDate);
}

/// <summary>Strategy: highest priority first, using the manual merge sort.</summary>
public sealed class PrioritySortStrategy : ISortStrategy<TaskItem>
{
    public string Name => "Priority (highest first)";
    public string AlgorithmName => "Merge sort (manual)";
    public List<TaskItem> Sort(IReadOnlyList<TaskItem> items) =>
        SortingAlgorithms.MergeSort(items, TaskComparisons.ByPriorityDescending);
}

/// <summary>Strategy: title A-Z, using the manual insertion sort.</summary>
public sealed class TitleSortStrategy : ISortStrategy<TaskItem>
{
    public string Name => "Title (A-Z)";
    public string AlgorithmName => "Insertion sort (manual)";
    public List<TaskItem> Sort(IReadOnlyList<TaskItem> items) =>
        SortingAlgorithms.InsertionSort(items, TaskComparisons.ByTitle);
}

/// <summary>
/// Strategy: most urgent first. Calls the polymorphic CalculateUrgency,
/// so a bug and a standard task with the same priority score differently.
/// </summary>
public sealed class UrgencySortStrategy : ISortStrategy<TaskItem>
{
    private readonly Func<DateTime> _today;

    public UrgencySortStrategy(Func<DateTime> today)
    {
        _today = today ?? throw new ArgumentNullException(nameof(today));
    }

    public string Name => "Urgency score (most urgent first)";
    public string AlgorithmName => "Merge sort (manual)";

    public List<TaskItem> Sort(IReadOnlyList<TaskItem> items)
    {
        DateTime today = _today();
        return SortingAlgorithms.MergeSort(items, (a, b) =>
        {
            int result = b.CalculateUrgency(today).CompareTo(a.CalculateUrgency(today));
            return result != 0 ? result : TaskComparisons.ByDueDate(a, b);
        });
    }
}

/// <summary>Strategy: due date using .NET's built-in sort, for comparison with the manual one.</summary>
public sealed class BuiltInDueDateSortStrategy : ISortStrategy<TaskItem>
{
    public string Name => "Due date (soonest first)";
    public string AlgorithmName => "List.Sort (built-in)";
    public List<TaskItem> Sort(IReadOnlyList<TaskItem> items) =>
        SortingAlgorithms.BuiltInSort(items, TaskComparisons.ByDueDate);
}
