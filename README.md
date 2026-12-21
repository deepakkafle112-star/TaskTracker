# Task & Project Tracker

A console application in C# that helps small teams organise their work. Users can create tasks with unique IDs, due dates, priorities and assignees. They can move tasks through **To-do → In progress → Done**, then search, sort and report on them. Tasks are saved to JSON, so nothing is lost between sessions. Important actions are written to a TXT log for auditing.

## Features

| Menu option | What it does |
|---|---|
| 1. View all tasks | A table sorted by due date. Overdue tasks are red, finished ones grey. |
| 2. Create a task | Standard task, **bug** (severity 1–5) or **feature** (story points 1–21). IDs are generated as `TSK-0001`, `TSK-0002`, ... |
| 3. Update task status | To-do / In progress / Done. Records the completion time. |
| 4. Edit task details | Change the title, description, due date, priority or assignee. Press Enter to keep a value. |
| 5. Delete a task | Asks for confirmation first. |
| 6. Search tasks | By ID (**binary search**), or by keyword, assignee or status (**linear search**). |
| 7. Sort tasks | By due date, priority, urgency score or title, with manual and built-in algorithms. |
| 8. Overdue and upcoming | Lists overdue tasks and tasks due in the next *N* days. |
| 9. Export report | Writes a CSV and a TXT report of overdue and upcoming tasks. |
| 10. Compare sorting algorithms | Times merge sort, insertion sort and `List.Sort` on your real tasks. |
| 11 / 12. Save / Reload | Manual save and reload. Every change is also auto-saved. |

On first run there is no data file, so the list starts empty. Every task you create, edit or delete is saved straight away to `Data/tasks.json` (next to `TaskTracker.sln`, outside `bin/`, so a rebuild cannot wipe it) and is loaded again the next time the app starts.

## How to run

### Visual Studio 2022 or later
1. Open `TaskTracker.sln`.
2. Right-click the **TaskTracker** project and choose **Set as Startup Project**.
3. Press **F5** to run with the debugger, or **Ctrl+F5** to run without it.
4. To run the tests, open **Test → Test Explorer** and click **Run All**.

### Command line (.NET 8 SDK or newer)
```bash
dotnet run --project TaskTracker
dotnet test
```

### Where the files are written
The app creates the `Data` and `Reports` folders next to `TaskTracker.sln`. If it can't find the solution file (for example, when the published app is run on its own), it creates them next to the executable instead.

| File | Purpose |
|---|---|
| `Data/tasks.json` | All tasks (JSON) |
| `Data/activity_log.txt` | Audit log (TXT) |
| `Reports/task_report_<date>_<time>.csv` / `.txt` | Exported reports |
| `Data/tasks.corrupt-<date>-<time>.json` | Copy of a damaged data file, if one was found |

## Project structure

```
TaskTracker.sln
├── TaskTracker/                 Console application
│   ├── Program.cs               Minimal entry point: builds and runs the app
│   ├── AppBootstrapper.cs       Composition root: creates and connects the objects
│   ├── AppPaths.cs              File locations
│   ├── Models/                  TaskItem (abstract), StandardTask, BugTask, FeatureTask, enums, TaskDraft
│   ├── Interfaces/              IEntity, IRepository<T>, IDataStore<T>, IAppLogger, ISortStrategy<T>, IReportExporter, ITaskItemFactory
│   ├── Services/                TaskService (business logic)
│   ├── Persistence/             InMemoryRepository<T>, JsonFileDataStore<T>
│   ├── Logging/                 FileLogger (singleton)
│   ├── Factories/               TaskItemFactory
│   ├── Algorithms/              SortingAlgorithms, SearchAlgorithms, SortBenchmark
│   ├── Sorting/                 Sort strategies and task comparisons
│   ├── Reports/                 TaskReport, CsvReportExporter, TextReportExporter
│   ├── Exceptions/              TaskTrackerException (base), DuplicateIdException, TaskNotFoundException, DataStoreException
│   └── UI/                      ConsoleMenu, ConsoleInput, ConsoleUi, MenuCommand
├── TaskTracker.Tests/           MSTest project (34 tests, 46 cases)
├── docs/
│   ├── requirements-analysis.md Requirements analysis of the brief
│   └── uml/                     UML diagrams (Mermaid source and browser viewer)
└── .github/workflows/ci.yml     Builds the solution and runs the tests on GitHub
```

## Design choices

### Object-oriented principles
- **Inheritance:** `StandardTask`, `BugTask` and `FeatureTask` inherit from the abstract class `TaskItem`.
- **Polymorphism:** `TypeLabel`, `GetExtraDetails()`, `CalculateUrgency()` and `IsValid()` are overridden. `BugTask` adds its severity to the urgency score. The urgency sort and the task table call these members on a `TaskItem` and don't need to know the subclass.
- **Interfaces:** the service depends only on `IRepository<T>`, `IDataStore<T>`, `IAppLogger` and `ITaskItemFactory`. These are passed in through its constructor (dependency injection).
- **Encapsulation:** every `TaskItem` property has a `private set`. The only way to change a task is through methods such as `ChangeStatus` and `UpdateDetails`, which validate the change first. `Program.cs` holds no logic, and `ConsoleMenu` only handles input and output.

### Design patterns, and why

| Pattern | Where | Why |
|---|---|---|
| **Repository** | `IRepository<T>` / `InMemoryRepository<T>` | Hides how tasks are stored. The `Dictionary` gives O(1) look-up and makes duplicate-ID checks easy. Being generic, it could store projects or users too. |
| **Factory** | `ITaskItemFactory` / `TaskItemFactory` | One place decides which subclass to build from the user's choice. Adding a new task type changes only the factory. |
| **Strategy** | `ISortStrategy<T>` + 5 strategies | The user picks a sort order at run time. New orders can be added without changing `TaskService` (open/closed principle). |
| **Singleton** | `FileLogger.Instance` | Every class must write to the same log file. One shared instance with a lock stops lines from different writers mixing. `Lazy<T>` makes creating it thread-safe. |
| **Command** (simple form) | `MenuCommand` list in `ConsoleMenu` | Each menu entry pairs a key, a label and an action. This replaces a long `switch`, and each action runs inside one shared error handler. |
| **Dependency injection** | `AppBootstrapper` → `TaskService` | The tests swap the real file store and logger for in-memory fakes, and fix "today" to a set date. |

### Data structures and generics
- `Dictionary<string, TaskItem>`, case-insensitive, inside the repository.
- `List<T>` and `IReadOnlyList<T>` for results, so callers can't change the internal collection.
- Generic types and methods: `IRepository<T>`, `IDataStore<T>`, `JsonFileDataStore<T>`, `ISortStrategy<T>`, `MergeSort<T>`, `BinarySearch<T, TKey>`, `LinearSearch<T>`.

### Algorithms
| Algorithm | Complexity | Used for |
|---|---|---|
| Merge sort (manual) | O(n log n), stable | Due date, priority and urgency sorts; sorting by ID before a binary search |
| Insertion sort (manual) | O(n²), stable | Title sort; comparison benchmark |
| `List.Sort` (built-in introsort) | O(n log n), not stable | Comparison strategy and benchmark |
| Binary search (manual) | O(log n) | Finding a task by ID |
| Linear search (manual) | O(n) | Keyword, assignee and status search; overdue and upcoming filters |

Menu option 10 runs all three sorts on the user's real tasks. It then repeats them on about 3,000 copies to show the O(n²) cost of insertion sort.

### Persistence and error handling
- **JSON** uses `System.Text.Json` with polymorphic type information (`"taskType": "bug"`), so subclasses survive a save and reload.
- **Missing file:** normal on first run. The app logs it, starts with an empty list, and creates the file on the first save.
- **Malformed JSON** or an unknown task type: the bad file is copied to `tasks.corrupt-<date>-<time>.json` so no data is lost. The user sees a warning and the app starts empty.
- **Invalid records** (empty title, severity out of range, duplicate ID) are skipped one by one and logged. Valid records still load.
- **Safe saves:** each save writes `tasks.json.tmp`, then replaces the real file, so a crash during a save can't corrupt it.
- **Disk or permission errors** are wrapped in `DataStoreException` and shown to the user. If the file couldn't be read, auto-save is turned off so it isn't overwritten.
- **User input** is validated in `ConsoleInput`, which asks again until the value is valid. Every menu action runs inside `ConsoleMenu.RunSafely`, so no single error can crash the app.
- **Logging:** creation, status changes, edits, deletions, loads, saves, reports and errors all go to `activity_log.txt` with a timestamp and level.

## Testing

The `TaskTracker.Tests` project uses **MSTest** and has 34 test methods across 4 classes. Some run with several inputs, which makes 46 test cases:

- `TaskServiceTests`: unique IDs, duplicate rejection, status updates, not-found errors, binary search by ID, keyword search, overdue and upcoming logic, sorting, skipping duplicates on load.
- `AlgorithmTests`: merge sort against built-in sort, stability, edge cases (empty list, one item, reversed, duplicates), binary and linear search, benchmark.
- `TaskItemTests`: the factory builds the right subclass, polymorphic urgency, validation, editing.
- `PersistenceAndReportTests`: JSON round trip with subclasses, missing file, three kinds of malformed file, invalid records, CSV escaping, CSV report content, write errors.

The tests use in-memory fakes (`InMemoryDataStore`, `InMemoryLogger`) and a fixed date, so they give the same result on any day. GitHub Actions builds the solution and runs every test on each push to `main` and on each pull request.

## UML

The diagram sources are in [`docs/uml/`](docs/uml). GitHub draws them automatically below. To export PNGs for the design document, open `docs/uml/uml-viewer.html` or paste a `.mmd` file into <https://mermaid.live>.

### Class diagram
```mermaid
classDiagram
    direction TB

    class IEntity {
        <<interface>>
        +string Id
    }
    class IRepository~T~ {
        <<interface>>
        +int Count
        +Add(T item)
        +Remove(string id) bool
        +GetById(string id) T
        +Exists(string id) bool
        +GetAll() IReadOnlyList~T~
        +Clear()
    }
    class IDataStore~T~ {
        <<interface>>
        +string Location
        +string LastLoadProblem
        +Load() IReadOnlyList~T~
        +Save(IEnumerable~T~ items)
    }
    class IAppLogger {
        <<interface>>
        +Log(LogLevel level, string message)
    }
    class ITaskItemFactory {
        <<interface>>
        +Create(string id, TaskDraft draft, DateTime createdAt) TaskItem
    }
    class ISortStrategy~T~ {
        <<interface>>
        +string Name
        +string AlgorithmName
        +Sort(IReadOnlyList~T~ items) List~T~
    }
    class IReportExporter {
        <<interface>>
        +string FormatName
        +string FileExtension
        +Export(TaskReport report, string filePath)
    }

    class TaskItem {
        <<abstract>>
        +string Id
        +string Title
        +string Description
        +DateTime DueDate
        +Priority Priority
        +string Assignee
        +WorkStatus Status
        +DateTime CreatedAt
        +DateTime? CompletedAt
        +TaskKind Kind*
        +string TypeLabel*
        +GetExtraDetails()* string
        +CalculateUrgency(DateTime today) int
        +ChangeStatus(WorkStatus status, DateTime at)
        +UpdateDetails(...)
        +IsOverdue(DateTime today) bool
        +IsDueWithin(DateTime today, int days) bool
        +IsValid(out string reason) bool
    }
    class StandardTask
    class BugTask {
        +int Severity
        +CalculateUrgency(DateTime today) int
        +ChangeSeverity(int severity)
    }
    class FeatureTask {
        +int StoryPoints
    }
    class Priority {
        <<enumeration>>
        Low
        Medium
        High
        Critical
    }
    class WorkStatus {
        <<enumeration>>
        ToDo
        InProgress
        Done
    }

    class TaskService {
        -IRepository~TaskItem~ _repository
        -IDataStore~TaskItem~ _dataStore
        -IAppLogger _logger
        -ITaskItemFactory _factory
        -Func~DateTime~ _clock
        +bool AutoSave
        +LoadTasks() int
        +SaveTasks()
        +CreateTask(TaskDraft draft) TaskItem
        +AddTask(TaskItem task)
        +UpdateStatus(string id, WorkStatus status)
        +UpdateDetails(string id, ...)
        +DeleteTask(string id)
        +FindById(string id) TaskItem
        +SearchByKeyword(string keyword) List~TaskItem~
        +GetSortedTasks(ISortStrategy~TaskItem~ s) List~TaskItem~
        +GetOverdueTasks() List~TaskItem~
        +GetUpcomingTasks(int days) List~TaskItem~
        +ExportReport(IReportExporter e, string dir, int days) string
    }
    class InMemoryRepository~T~ {
        -Dictionary~string,T~ _items
    }
    class JsonFileDataStore~T~
    class FileLogger {
        <<singleton>>
        +FileLogger Instance$
    }
    class TaskItemFactory
    class DueDateSortStrategy
    class PrioritySortStrategy
    class UrgencySortStrategy
    class TitleSortStrategy
    class BuiltInDueDateSortStrategy
    class CsvReportExporter
    class TextReportExporter
    class SortingAlgorithms {
        <<static>>
        +MergeSort(list, comparison)$ List~T~
        +InsertionSort(list, comparison)$ List~T~
        +BuiltInSort(list, comparison)$ List~T~
    }
    class SearchAlgorithms {
        <<static>>
        +LinearSearch(items, match)$ List~T~
        +BinarySearch(sorted, key, keySelector)$ int
    }
    class ConsoleMenu {
        -List~MenuCommand~ _commands
        +Run()
    }
    class AppBootstrapper {
        <<static>>
        +Build()$ ConsoleMenu
    }

    IEntity <|.. TaskItem
    TaskItem <|-- StandardTask
    TaskItem <|-- BugTask
    TaskItem <|-- FeatureTask
    TaskItem --> Priority
    TaskItem --> WorkStatus

    IRepository <|.. InMemoryRepository
    IDataStore <|.. JsonFileDataStore
    IAppLogger <|.. FileLogger
    ITaskItemFactory <|.. TaskItemFactory
    ISortStrategy <|.. DueDateSortStrategy
    ISortStrategy <|.. PrioritySortStrategy
    ISortStrategy <|.. UrgencySortStrategy
    ISortStrategy <|.. TitleSortStrategy
    ISortStrategy <|.. BuiltInDueDateSortStrategy
    IReportExporter <|.. CsvReportExporter
    IReportExporter <|.. TextReportExporter

    TaskService o-- IRepository
    TaskService o-- IDataStore
    TaskService o-- IAppLogger
    TaskService o-- ITaskItemFactory
    TaskService ..> ISortStrategy : uses
    TaskService ..> IReportExporter : uses
    TaskService ..> SearchAlgorithms : uses
    DueDateSortStrategy ..> SortingAlgorithms : uses
    PrioritySortStrategy ..> SortingAlgorithms : uses
    UrgencySortStrategy ..> SortingAlgorithms : uses
    TitleSortStrategy ..> SortingAlgorithms : uses
    BuiltInDueDateSortStrategy ..> SortingAlgorithms : uses
    TaskService ..> SortingAlgorithms : uses
    TaskItemFactory ..> TaskItem : creates
    ConsoleMenu --> TaskService
    AppBootstrapper ..> ConsoleMenu : builds
```

### Sequence diagram: creating a task
```mermaid
sequenceDiagram
    actor User
    participant Menu as ConsoleMenu
    participant Input as ConsoleInput
    participant Service as TaskService
    participant Factory as TaskItemFactory
    participant Repo as InMemoryRepository
    participant Logger as FileLogger
    participant Store as JsonFileDataStore

    User->>Menu: chooses "2. Create a task"
    Menu->>Input: ReadEnum, ReadRequired, ReadDate, ...
    Input-->>Menu: validated values
    Menu->>Service: CreateTask(draft)
    alt due date is in the past
        Service-->>Menu: throw ArgumentException
        Menu-->>User: show red error message
    else valid
        Service->>Service: GenerateNextId() -> "TSK-0011"
        Service->>Factory: Create(id, draft, now)
        Factory-->>Service: new BugTask / FeatureTask / StandardTask
        Service->>Repo: Add(task)
        Service->>Logger: Info("Created bug TSK-0011 ...")
        Logger->>Logger: append line to activity_log.txt
        Service->>Store: Save(all tasks)
        Store->>Store: write tasks.json.tmp, then replace tasks.json
        Service-->>Menu: task
        Menu-->>User: "Created TSK-0011" + task details
    end
```

### Sequence diagram: updating a task's status
```mermaid
sequenceDiagram
    actor User
    participant Menu as ConsoleMenu
    participant Service as TaskService
    participant Sort as SortingAlgorithms
    participant Search as SearchAlgorithms
    participant Task as TaskItem
    participant Logger as FileLogger
    participant Store as JsonFileDataStore

    User->>Menu: "3. Update task status", enters TSK-0011
    Menu->>Service: GetById("TSK-0011")
    Service->>Sort: MergeSort(tasks, ById)
    Sort-->>Service: tasks sorted by ID
    Service->>Search: BinarySearch(sorted, "TSK-0011")
    alt not found
        Search-->>Service: -1
        Service-->>Menu: throw TaskNotFoundException
        Menu-->>User: "No task found with ID ..."
    else found
        Search-->>Service: index
        Service-->>Menu: task
        User->>Menu: picks "In progress"
        Menu->>Service: UpdateStatus(id, InProgress)
        Service->>Task: ChangeStatus(InProgress, now)
        Service->>Logger: Info("Status of TSK-0011 changed ...")
        Service->>Store: Save(all tasks)
        Menu-->>User: "TSK-0011 is now 'In progress'"
    end
```
