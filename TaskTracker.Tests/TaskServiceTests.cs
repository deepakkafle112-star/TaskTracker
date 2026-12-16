using TaskTracker.Exceptions;
using TaskTracker.Models;
using TaskTracker.Sorting;

namespace TaskTracker.Tests;

[TestClass]
public sealed class TaskServiceTests
{
    [TestMethod]
    public void CreateTask_GivesEachTaskAUniqueSequentialId()
    {
        var service = TestSetup.CreateService();

        TaskItem first = service.CreateTask(TestSetup.Draft("First"));
        TaskItem second = service.CreateTask(TestSetup.Draft("Second"));

        Assert.AreEqual("TSK-0001", first.Id);
        Assert.AreEqual("TSK-0002", second.Id);
        Assert.AreEqual(2, service.Count);
    }

    [TestMethod]
    public void CreateTask_SavesAndLogsTheNewTask()
    {
        var service = TestSetup.CreateService(out var store, out var logger);

        TaskItem task = service.CreateTask(TestSetup.Draft("Logged task"));

        Assert.HasCount(1, store.Items);                                     // auto-saved
        Assert.Contains(e => e.Message.Contains(task.Id) && e.Message.Contains("Created"), logger.Entries);
    }

    [TestMethod]
    public void CreateTask_WithDueDateInThePast_ThrowsAndAddsNothing()
    {
        var service = TestSetup.CreateService();

        Assert.ThrowsExactly<ArgumentException>(() => service.CreateTask(TestSetup.Draft(dueInDays: -1)));
        Assert.AreEqual(0, service.Count);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void CreateTask_WithEmptyTitle_Throws(string title)
    {
        var service = TestSetup.CreateService();

        Assert.ThrowsExactly<ArgumentException>(() => service.CreateTask(TestSetup.Draft(title)));
    }

    [TestMethod]
    public void AddTask_WithDuplicateId_ThrowsDuplicateIdException()
    {
        var service = TestSetup.CreateService();
        service.AddTask(TestSetup.Task("TSK-0007", 3));

        // IDs are compared without case, so this is still a duplicate.
        var ex = Assert.ThrowsExactly<DuplicateIdException>(() => service.AddTask(TestSetup.Task("tsk-0007", 4)));

        Assert.AreEqual("tsk-0007", ex.Id);
        Assert.AreEqual(1, service.Count);
    }

    [TestMethod]
    public void CreateTask_AfterLoadingExistingTasks_ContinuesFromTheHighestId()
    {
        var service = TestSetup.CreateService(out var store, out _);
        store.Items.Add(TestSetup.Task("TSK-0041", 3));
        store.Items.Add(TestSetup.Task("TSK-0007", 3));
        service.LoadTasks();

        TaskItem created = service.CreateTask(TestSetup.Draft());

        Assert.AreEqual("TSK-0042", created.Id);
    }

    [TestMethod]
    public void UpdateStatus_ToDone_ChangesStatusAndRecordsCompletionTime()
    {
        var service = TestSetup.CreateService();
        TaskItem task = service.CreateTask(TestSetup.Draft());

        service.UpdateStatus(task.Id, WorkStatus.Done);

        Assert.AreEqual(WorkStatus.Done, task.Status);
        Assert.AreEqual(TestSetup.Today, task.CompletedAt);
    }

    [TestMethod]
    public void UpdateStatus_ForUnknownId_ThrowsTaskNotFoundException()
    {
        var service = TestSetup.CreateService();

        Assert.ThrowsExactly<TaskNotFoundException>(() => service.UpdateStatus("TSK-9999", WorkStatus.Done));
    }

    [TestMethod]
    public void UpdateStatus_ToTheSameStatus_ThrowsInvalidOperationException()
    {
        var service = TestSetup.CreateService();
        TaskItem task = service.CreateTask(TestSetup.Draft());

        Assert.ThrowsExactly<InvalidOperationException>(() => service.UpdateStatus(task.Id, WorkStatus.ToDo));
    }

    [TestMethod]
    public void FindById_UsesBinarySearchAndIgnoresCase()
    {
        var service = TestSetup.CreateService();
        for (int i = 0; i < 20; i++)
            service.CreateTask(TestSetup.Draft($"Task {i}"));

        Assert.AreEqual("Task 12", service.FindById("tsk-0013")?.Title);
        Assert.IsNull(service.FindById("TSK-0500"));
    }

    [TestMethod]
    public void SearchByKeyword_MatchesTitleDescriptionAndAssigneeCaseInsensitively()
    {
        var service = TestSetup.CreateService();
        service.CreateTask(TestSetup.Draft("Fix LOGIN bug"));
        service.CreateTask(TestSetup.Draft("Write docs", assignee: "Loginov"));
        service.CreateTask(TestSetup.Draft("Unrelated"));

        List<TaskItem> results = service.SearchByKeyword("login");

        Assert.HasCount(2, results);
    }

    [TestMethod]
    public void GetOverdueTasks_ReturnsOnlyUnfinishedPastDueTasks_SortedByDueDate()
    {
        var service = TestSetup.CreateService();
        service.AddTask(TestSetup.Task("TSK-0001", -1, title: "Late by 1"));
        service.AddTask(TestSetup.Task("TSK-0002", -5, title: "Late by 5"));
        service.AddTask(TestSetup.Task("TSK-0003", 0, title: "Due today"));
        service.AddTask(TestSetup.Task("TSK-0004", -3, title: "Late but done"));
        service.UpdateStatus("TSK-0004", WorkStatus.Done);

        List<TaskItem> overdue = service.GetOverdueTasks();

        CollectionAssert.AreEqual(new[] { "TSK-0002", "TSK-0001" }, overdue.Select(t => t.Id).ToList());
    }

    [TestMethod]
    public void GetUpcomingTasks_IncludesTodayUpToTheGivenNumberOfDays()
    {
        var service = TestSetup.CreateService();
        service.AddTask(TestSetup.Task("TSK-0001", 0));
        service.AddTask(TestSetup.Task("TSK-0002", 7));
        service.AddTask(TestSetup.Task("TSK-0003", 8));
        service.AddTask(TestSetup.Task("TSK-0004", -1));

        CollectionAssert.AreEqual(new[] { "TSK-0001", "TSK-0002" }, service.GetUpcomingTasks(7).Select(t => t.Id).ToList());
    }

    [TestMethod]
    public void GetSortedTasks_ByPriority_PutsHighestPriorityFirst()
    {
        var service = TestSetup.CreateService();
        service.AddTask(TestSetup.Task("TSK-0001", 3, Priority.Low));
        service.AddTask(TestSetup.Task("TSK-0002", 3, Priority.Critical));
        service.AddTask(TestSetup.Task("TSK-0003", 1, Priority.Medium));

        List<TaskItem> sorted = service.GetSortedTasks(new PrioritySortStrategy());

        CollectionAssert.AreEqual(new[] { "TSK-0002", "TSK-0003", "TSK-0001" }, sorted.Select(t => t.Id).ToList());
    }

    [TestMethod]
    public void LoadTasks_SkipsDuplicateIdsInTheFile()
    {
        var service = TestSetup.CreateService(out var store, out var logger);
        store.Items.Add(TestSetup.Task("TSK-0001", 1, title: "Original"));
        store.Items.Add(TestSetup.Task("TSK-0001", 2, title: "Copy"));

        int loaded = service.LoadTasks();

        Assert.AreEqual(1, loaded);
        Assert.AreEqual(1, service.LastLoadSkipped);
        Assert.Contains(e => e.Message.Contains("duplicate"), logger.Entries);
    }
}
