namespace TaskTracker.Algorithms;

/// <summary>Hand-written search algorithms.</summary>
public static class SearchAlgorithms
{
    /// <summary>
    /// Linear search: checks every item, O(n). Works on unsorted data and
    /// with any condition, so it is used for keyword, assignee and status searches.
    /// </summary>
    public static List<T> LinearSearch<T>(IEnumerable<T> items, Predicate<T> match)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(match);

        var results = new List<T>();
        foreach (T item in items)
        {
            if (match(item))
                results.Add(item);
        }
        return results;
    }

    /// <summary>
    /// Binary search: O(log n), but the list MUST already be sorted by the same key
    /// and comparer. Halves the search range each step. Used to find a task by ID.
    /// </summary>
    /// <returns>The index of the match, or -1 if there is none.</returns>
    public static int BinarySearch<T, TKey>(IReadOnlyList<T> sortedItems, TKey key,
                                            Func<T, TKey> keySelector, IComparer<TKey>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(sortedItems);
        ArgumentNullException.ThrowIfNull(keySelector);
        comparer ??= Comparer<TKey>.Default;

        int low = 0;
        int high = sortedItems.Count - 1;

        while (low <= high)
        {
            int middle = low + (high - low) / 2;   // avoids int overflow of (low + high)
            int result = comparer.Compare(keySelector(sortedItems[middle]), key);

            if (result == 0)
                return middle;
            if (result < 0)
                low = middle + 1;   // key is in the right half
            else
                high = middle - 1;  // key is in the left half
        }
        return -1;
    }
}
