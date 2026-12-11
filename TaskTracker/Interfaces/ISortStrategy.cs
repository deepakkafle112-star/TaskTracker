namespace TaskTracker.Interfaces;

/// <summary>
/// A way of ordering a list (Strategy pattern). The menu lets the user
/// pick a strategy at run time without the service knowing the details.
/// </summary>
public interface ISortStrategy<T>
{
    /// <summary>Shown in the menu, e.g. "Due date (soonest first)".</summary>
    string Name { get; }

    /// <summary>The algorithm used, e.g. "Merge sort (manual)".</summary>
    string AlgorithmName { get; }

    /// <summary>Returns a new sorted list; the input is not changed.</summary>
    List<T> Sort(IReadOnlyList<T> items);
}
