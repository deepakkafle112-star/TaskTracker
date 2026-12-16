using TaskTracker.Algorithms;
using TaskTracker.Models;
using TaskTracker.Sorting;

namespace TaskTracker.Tests;

[TestClass]
public sealed class AlgorithmTests
{
    [TestMethod]
    public void MergeSort_SortsTasksByDueDate_SameAsBuiltInSort()
    {
        var tasks = new List<TaskItem>
        {
            TestSetup.Task("TSK-0001", 9),
            TestSetup.Task("TSK-0002", -2),
            TestSetup.Task("TSK-0003", 4, Priority.Low),
            TestSetup.Task("TSK-0004", 4, Priority.High),
            TestSetup.Task("TSK-0005", 0)
        };

        List<TaskItem> manual = SortingAlgorithms.MergeSort(tasks, TaskComparisons.ByDueDate);
        List<TaskItem> builtIn = SortingAlgorithms.BuiltInSort(tasks, TaskComparisons.ByDueDate);

        CollectionAssert.AreEqual(new[] { "TSK-0002", "TSK-0005", "TSK-0004", "TSK-0003", "TSK-0001" }, manual.Select(t => t.Id).ToList());
        CollectionAssert.AreEqual(builtIn.Select(t => t.Id).ToList(), manual.Select(t => t.Id).ToList());
    }

    [TestMethod]
    public void MergeSort_IsStable_EqualItemsKeepTheirOriginalOrder()
    {
        var items = new List<(int Key, string Label)> { (2, "a"), (1, "b"), (2, "c"), (1, "d") };

        var sorted = SortingAlgorithms.MergeSort(items, (x, y) => x.Key.CompareTo(y.Key));

        CollectionAssert.AreEqual(new[] { "b", "d", "a", "c" }, sorted.Select(i => i.Label).ToList());
    }

    [TestMethod]
    public void MergeSort_DoesNotChangeTheInputList()
    {
        var numbers = new List<int> { 3, 1, 2 };

        SortingAlgorithms.MergeSort(numbers, (a, b) => a.CompareTo(b));

        CollectionAssert.AreEqual(new[] { 3, 1, 2 }, numbers);
    }

    [TestMethod]
    [DataRow(new int[0])]
    [DataRow(new[] { 5 })]
    [DataRow(new[] { 5, 4, 3, 2, 1 })]
    [DataRow(new[] { 1, 3, 3, 2, 9, 0, -4 })]
    public void InsertionSortAndMergeSort_MatchBuiltInSortForEdgeCases(int[] input)
    {
        var expected = input.OrderBy(n => n).ToList();

        CollectionAssert.AreEqual(expected, SortingAlgorithms.MergeSort(input, (a, b) => a.CompareTo(b)));
        CollectionAssert.AreEqual(expected, SortingAlgorithms.InsertionSort(input, (a, b) => a.CompareTo(b)));
    }

    [TestMethod]
    [DataRow("TSK-0001", 0)]
    [DataRow("TSK-0004", 2)]
    [DataRow("TSK-0009", 5)]
    [DataRow("TSK-0003", -1)]
    [DataRow("TSK-9999", -1)]
    public void BinarySearch_FindsIdsInASortedList(string id, int expectedIndex)
    {
        var sortedIds = new List<string> { "TSK-0001", "TSK-0002", "TSK-0004", "TSK-0004b", "TSK-0007", "TSK-0009" };

        int index = SearchAlgorithms.BinarySearch(sortedIds, id, s => s, StringComparer.Ordinal);

        Assert.AreEqual(expectedIndex, index);
    }

    [TestMethod]
    public void LinearSearch_ReturnsEveryMatchInOriginalOrder()
    {
        var numbers = new[] { 4, 7, 10, 3, 8 };

        List<int> even = SearchAlgorithms.LinearSearch(numbers, n => n % 2 == 0);

        CollectionAssert.AreEqual(new[] { 4, 10, 8 }, even);
    }

    [TestMethod]
    public void SortBenchmark_ReportsThatAllAlgorithmsAgree()
    {
        var tasks = Enumerable.Range(1, 50)
                              .Select(i => (TaskItem)TestSetup.Task($"TSK-{i:D4}", (i * 37) % 23 - 10))
                              .ToList();

        SortComparisonResult result = SortBenchmark.Compare(tasks, TaskComparisons.ByDueDate);

        Assert.IsTrue(result.AllResultsMatch);
        Assert.HasCount(3, result.Timings);
    }
}
