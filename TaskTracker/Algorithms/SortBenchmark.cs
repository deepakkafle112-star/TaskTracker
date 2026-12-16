using System.Diagnostics;

namespace TaskTracker.Algorithms;

/// <summary>Timing of one algorithm in a comparison run.</summary>
public sealed record SortTiming(string Algorithm, double Milliseconds);

/// <summary>Result of sorting the same data with each algorithm.</summary>
public sealed record SortComparisonResult(int ItemCount, IReadOnlyList<SortTiming> Timings, bool AllResultsMatch);

/// <summary>Runs merge sort, insertion sort and List.Sort on the same data and times them.</summary>
public static class SortBenchmark
{
    public static SortComparisonResult Compare<T>(IReadOnlyList<T> data, Comparison<T> comparison)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(comparison);

        var timings = new List<SortTiming>();
        List<T> merge = Time("Merge sort (manual)", () => SortingAlgorithms.MergeSort(data, comparison), timings);
        List<T> insertion = Time("Insertion sort (manual)", () => SortingAlgorithms.InsertionSort(data, comparison), timings);
        List<T> builtIn = Time("List.Sort (built-in)", () => SortingAlgorithms.BuiltInSort(data, comparison), timings);

        bool match = SameOrder(merge, builtIn, comparison) && SameOrder(merge, insertion, comparison);
        return new SortComparisonResult(data.Count, timings, match);
    }

    private static List<T> Time<T>(string name, Func<List<T>> sort, List<SortTiming> timings)
    {
        var stopwatch = Stopwatch.StartNew();
        List<T> result = sort();
        stopwatch.Stop();
        timings.Add(new SortTiming(name, stopwatch.Elapsed.TotalMilliseconds));
        return result;
    }

    // Two results "match" when every position holds items that compare as equal.
    // (List.Sort is not stable, so equal items may swap places.)
    private static bool SameOrder<T>(List<T> a, List<T> b, Comparison<T> comparison)
    {
        if (a.Count != b.Count)
            return false;
        for (int i = 0; i < a.Count; i++)
        {
            if (comparison(a[i], b[i]) != 0)
                return false;
        }
        return true;
    }
}
