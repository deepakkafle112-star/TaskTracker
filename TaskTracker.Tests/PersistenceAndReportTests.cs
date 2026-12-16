using TaskTracker.Exceptions;
using TaskTracker.Models;
using TaskTracker.Persistence;
using TaskTracker.Reports;

namespace TaskTracker.Tests;

/// <summary>Tests that use real files in a temporary folder, deleted afterwards.</summary>
[TestClass]
public sealed class PersistenceAndReportTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "TaskTrackerTests_" + Guid.NewGuid().ToString("N"));
    private readonly InMemoryLogger _logger = new();

    public PersistenceAndReportTests() => Directory.CreateDirectory(_folder);

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private string FilePath(string name = "tasks.json") => Path.Combine(_folder, name);

    [TestMethod]
    public void JsonStore_SaveThenLoad_KeepsAllFieldsAndSubclasses()
    {
        var store = new JsonFileDataStore<TaskItem>(FilePath(), _logger);
        var bug = new BugTask("TSK-0001", "Crash on save", "details", TestSetup.Today.AddDays(2),
                              Priority.Critical, "Bob", TestSetup.Today, severity: 5);
        var feature = new FeatureTask("TSK-0002", "Dark mode", "", TestSetup.Today.AddDays(9),
                                      Priority.Low, "Alice", TestSetup.Today, storyPoints: 8);
        feature.ChangeStatus(WorkStatus.InProgress, TestSetup.Today);

        store.Save(new TaskItem[] { bug, feature });
        IReadOnlyList<TaskItem> loaded = store.Load();

        Assert.HasCount(2, loaded);
        var loadedBug = Assert.IsInstanceOfType<BugTask>(loaded[0]);
        Assert.AreEqual(5, loadedBug.Severity);
        Assert.AreEqual("Crash on save", loadedBug.Title);
        Assert.AreEqual(Priority.Critical, loadedBug.Priority);
        var loadedFeature = Assert.IsInstanceOfType<FeatureTask>(loaded[1]);
        Assert.AreEqual(8, loadedFeature.StoryPoints);
        Assert.AreEqual(WorkStatus.InProgress, loadedFeature.Status);
    }

    [TestMethod]
    public void JsonStore_MissingFile_ReturnsEmptyListWithoutProblem()
    {
        var store = new JsonFileDataStore<TaskItem>(FilePath("does-not-exist.json"), _logger);

        IReadOnlyList<TaskItem> loaded = store.Load();

        Assert.IsEmpty(loaded);
        Assert.IsNull(store.LastLoadProblem); // first run is normal, not a problem to show the user
        Assert.Contains(e => e.Message.Contains("not found"), _logger.Entries);
    }

    [TestMethod]
    [DataRow("{ this is not json ")]
    [DataRow("[ { \"taskType\": \"spaceship\", \"id\": \"TSK-0001\" } ]")]
    [DataRow("[ { \"id\": \"TSK-0001\", \"title\": \"no type\" } ]")]
    public void JsonStore_MalformedFile_ReturnsEmptyListAndKeepsABackup(string badJson)
    {
        File.WriteAllText(FilePath(), badJson);
        var store = new JsonFileDataStore<TaskItem>(FilePath(), _logger);

        IReadOnlyList<TaskItem> loaded = store.Load();

        Assert.IsEmpty(loaded);
        Assert.IsNotNull(store.LastCorruptBackupPath);
        Assert.AreEqual(badJson, File.ReadAllText(store.LastCorruptBackupPath!));
    }

    [TestMethod]
    public void TaskService_LoadingInvalidRecord_SkipsItButKeepsValidOnes()
    {
        File.WriteAllText(FilePath(), """
            [
              { "taskType": "standard", "id": "TSK-0001", "title": "Good", "dueDate": "2026-03-12T00:00:00", "priority": "High", "status": "ToDo" },
              { "taskType": "bug", "id": "TSK-0002", "title": "Bad severity", "dueDate": "2026-03-12T00:00:00", "severity": 42 },
              { "taskType": "standard", "id": "TSK-0003", "title": "", "dueDate": "2026-03-12T00:00:00" }
            ]
            """);
        var service = new Services.TaskService(new InMemoryRepository<TaskItem>(),
            new JsonFileDataStore<TaskItem>(FilePath(), _logger), _logger, new Factories.TaskItemFactory(), () => TestSetup.Today);

        int count = service.LoadTasks();

        Assert.AreEqual(1, count);
        Assert.AreEqual(2, service.LastLoadSkipped);
    }

    [TestMethod]
    public void CsvExporter_QuotesFieldsThatContainCommasAndQuotes()
    {
        Assert.AreEqual("plain", CsvReportExporter.Escape("plain"));
        Assert.AreEqual("\"Fix login, signup\"", CsvReportExporter.Escape("Fix login, signup"));
        Assert.AreEqual("\"Say \"\"hi\"\"\"", CsvReportExporter.Escape("Say \"hi\""));
    }

    [TestMethod]
    public void ExportReport_WritesCsvWithOverdueAndUpcomingRows()
    {
        var service = TestSetup.CreateService();
        service.AddTask(TestSetup.Task("TSK-0001", -2, title: "Late, very late"));
        service.AddTask(TestSetup.Task("TSK-0002", 3, title: "Soon"));
        service.AddTask(TestSetup.Task("TSK-0003", 30, title: "Far away"));

        string path = service.ExportReport(new CsvReportExporter(), _folder, upcomingDays: 7);
        string[] lines = File.ReadAllLines(path);

        Assert.HasCount(3, lines);  // header + 1 overdue + 1 upcoming
        Assert.StartsWith("Overdue,TSK-0001,Task,\"Late, very late\"", lines[1]);
        Assert.StartsWith("Upcoming,TSK-0002", lines[2]);
    }

    [TestMethod]
    public void JsonStore_SaveToFolderThatIsAFile_ThrowsDataStoreException()
    {
        string blocker = FilePath("blocker");
        File.WriteAllText(blocker, "I am a file, not a folder");
        var store = new JsonFileDataStore<TaskItem>(Path.Combine(blocker, "tasks.json"), _logger);

        Assert.ThrowsExactly<DataStoreException>(() => store.Save(Array.Empty<TaskItem>()));
    }
}
