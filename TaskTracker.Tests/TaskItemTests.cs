using TaskTracker.Factories;
using TaskTracker.Models;

namespace TaskTracker.Tests;

[TestClass]
public sealed class TaskItemTests
{
    [TestMethod]
    [DataRow(TaskKind.Standard, typeof(StandardTask))]
    [DataRow(TaskKind.Bug, typeof(BugTask))]
    [DataRow(TaskKind.Feature, typeof(FeatureTask))]
    public void Factory_CreatesTheRightSubclassForEachKind(TaskKind kind, Type expectedType)
    {
        var factory = new TaskItemFactory();

        TaskItem task = factory.Create("TSK-0001", TestSetup.Draft(kind: kind), TestSetup.Today);

        Assert.AreEqual(expectedType, task.GetType());
        Assert.AreEqual(kind, task.Kind);
    }

    [TestMethod]
    public void CalculateUrgency_IsPolymorphic_BugScoresHigherThanEqualStandardTask()
    {
        DateTime due = TestSetup.Today.AddDays(3);
        TaskItem standard = new StandardTask("TSK-0001", "A", "", due, Priority.High, "x", TestSetup.Today);
        TaskItem bug = new BugTask("TSK-0002", "B", "", due, Priority.High, "x", TestSetup.Today, severity: 4);

        Assert.AreEqual(standard.CalculateUrgency(TestSetup.Today) + 4 * 3, bug.CalculateUrgency(TestSetup.Today));
    }

    [TestMethod]
    public void BugTask_WithSeverityOutOfRange_Throws()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            new BugTask("TSK-0001", "Bug", "", TestSetup.Today, Priority.Low, "x", TestSetup.Today, severity: 9));
    }

    [TestMethod]
    public void UpdateDetails_WithInvalidTitle_LeavesTheTaskUnchanged()
    {
        StandardTask task = TestSetup.Task("TSK-0001", 3, Priority.Low, "Original");

        Assert.ThrowsExactly<ArgumentException>(() => task.UpdateDetails(title: " ", priority: Priority.Critical));

        Assert.AreEqual("Original", task.Title);
        Assert.AreEqual(Priority.Low, task.Priority);
    }

    [TestMethod]
    public void ChangeStatus_BackFromDone_ClearsCompletionTime()
    {
        StandardTask task = TestSetup.Task("TSK-0001", 3);
        task.ChangeStatus(WorkStatus.Done, TestSetup.Today);

        task.ChangeStatus(WorkStatus.InProgress, TestSetup.Today.AddHours(1));

        Assert.IsNull(task.CompletedAt);
        Assert.IsFalse(task.IsOverdue(TestSetup.Today));
    }
}
