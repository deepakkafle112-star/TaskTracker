namespace TaskTracker.Algorithms;

/// <summary>
/// Hand-written sorting algorithms. Both are generic, so they work on tasks
/// (or anything else) with whatever comparison the caller passes in.
/// </summary>
public static class SortingAlgorithms
{
    /// <summary>
    /// Merge sort: O(n log n) in every case, and stable (items that compare
    /// equal keep their original order). Returns a new list.
    /// </summary>
    public static List<T> MergeSort<T>(IReadOnlyList<T> items, Comparison<T> comparison)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(comparison);

        T[] array = items.ToArray();
        T[] buffer = new T[array.Length];
        MergeSortRange(array, buffer, 0, array.Length - 1, comparison);
        return array.ToList();
    }

    /// <summary>
    /// Insertion sort: O(n^2) but simple and stable. Fast for small or
    /// nearly-sorted lists. Included to compare against merge sort. Returns a new list.
    /// </summary>
    public static List<T> InsertionSort<T>(IReadOnlyList<T> items, Comparison<T> comparison)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(comparison);

        List<T> result = items.ToList();
        for (int i = 1; i < result.Count; i++)
        {
            T current = result[i];
            int j = i - 1;
            while (j >= 0 && comparison(result[j], current) > 0)
            {
                result[j + 1] = result[j];
                j--;
            }
            result[j + 1] = current;
        }
        return result;
    }

    /// <summary>
    /// .NET's built-in List.Sort (introsort, O(n log n), NOT stable).
    /// Wrapped here so it can be compared with the manual algorithms.
    /// </summary>
    public static List<T> BuiltInSort<T>(IReadOnlyList<T> items, Comparison<T> comparison)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(comparison);

        List<T> result = items.ToList();
        result.Sort(comparison);
        return result;
    }

    private static void MergeSortRange<T>(T[] array, T[] buffer, int left, int right, Comparison<T> comparison)
    {
        if (left >= right)
            return;

        int middle = left + (right - left) / 2;
        MergeSortRange(array, buffer, left, middle, comparison);
        MergeSortRange(array, buffer, middle + 1, right, comparison);
        Merge(array, buffer, left, middle, right, comparison);
    }

    private static void Merge<T>(T[] array, T[] buffer, int left, int middle, int right, Comparison<T> comparison)
    {
        int i = left;        // walks the left half
        int j = middle + 1;  // walks the right half
        int k = left;        // next free slot in buffer

        while (i <= middle && j <= right)
        {
            // "<= 0" takes from the left half on ties, which keeps the sort stable.
            buffer[k++] = comparison(array[i], array[j]) <= 0 ? array[i++] : array[j++];
        }
        while (i <= middle) buffer[k++] = array[i++];
        while (j <= right) buffer[k++] = array[j++];

        Array.Copy(buffer, left, array, left, right - left + 1);
    }
}
