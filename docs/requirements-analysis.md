# Requirements Analysis – CET2007 Task & Project Tracker

Issue #1 · Week 1 (12–18 Dec 2026) · Deadline: before 7 Jan 2027

## 1. Scenario choice

**Chosen: Scenario 3 – Task & Project Tracking System.**

| Reason | Detail |
|---|---|
| Clear data model | A task has an ID, title, due date, priority, assignee and status: easy to show as classes, JSON and UML. |
| Natural algorithms | Sorting by **priority** or **deadline**, and searching by **ID** or keyword, are real needs rather than invented ones. |
| Natural inheritance | Bug, Feature and Standard tasks share most data but differ in a few fields and behaviours, which suits an abstract base class and polymorphism. |
| Easy to demonstrate | Overdue and upcoming reports are visible results in the screencast. |

The other two scenarios need the same skills; Scenario 3 gives the most obvious use for every required technique.

## 2. Functional requirements (from the brief)

| ID | Requirement | Brief wording |
|---|---|---|
| FR1 | Create a task with a **unique ID**, title, due date, priority and assignee | "create tasks with unique IDs, due dates, priorities, and assignees" |
| FR2 | Reject duplicate IDs | implied by "unique IDs" |
| FR3 | Update task status: **To-do → In progress → Done** | "Task statuses (to-do, in progress, done) must be updated" |
| FR4 | Edit and delete tasks | "add, update, search, sort" (Introduction) |
| FR5 | **Search** tasks (e.g. by ID, keyword or assignee) | "search tasks" |
| FR6 | **Sort** tasks by **priority** or **deadline** | "sort them by priority or deadline" |
| FR7 | Save tasks to file and load them on start-up | "Data must be stored in files so tasks are not lost between sessions" |
| FR8 | **Export a report** of overdue and upcoming tasks | "export a report highlighting overdue or upcoming tasks" |
| FR9 | **Log** important actions (task created, status changed) | "Logs should record important actions" |
| FR10 | Console menu giving access to all of the above | "console-based management system" |

## 3. Technical requirements (Task 2)

| ID | Requirement | How it will be met |
|---|---|---|
| TR1 | Classes, **inheritance**, **interfaces**, **polymorphism** | Abstract `TaskItem` with subclasses; interfaces for storage, logging and sorting |
| TR2 | **Encapsulation**; keep `Program.cs` minimal | Private setters with validating methods; logic in a service class |
| TR3 | **Collections and generics** | `List<T>`, `Dictionary<string, T>`, a generic repository `IRepository<T>` |
| TR4 | **JSON** persistence | `System.Text.Json` |
| TR5 | Logs in a **TXT** file | Timestamped lines appended to `activity_log.txt` |
| TR6 | Robust file I/O: **missing file**, **malformed data** | Missing file → start empty; bad JSON → back up the file, warn, continue |
| TR7 | At least one **search** (linear or binary) on real data | Binary search by ID; linear search by keyword |
| TR8 | At least one **sorting algorithm**, manual plus built-in for comparison | Manual merge sort or insertion sort vs `List.Sort` |
| TR9 | **Exception handling** for bad input and file errors | Custom exceptions; validated input; try/catch around each menu action |
| TR10 | **Design patterns**, explained in the screencast | e.g. Repository, Factory, Strategy, Singleton |
| TR11 | **Unit test project**, at least **5** tests | MSTest project referencing the app |

## 4. Deliverables checklist

| Deliverable | Task | Marks | Planned week |
|---|---|---:|---|
| UML class diagram | 1 | 20 (with below) | Week 1 |
| UML sequence diagram (at least one) | 1 | | Week 1 |
| GitHub repo with **regular commits** | 1 | | Every week |
| README.md (purpose, how to run, design choices) | 1 | | Week 4 |
| Agile board with screenshots | 1 | | Every week |
| Working C# console application | 2 | 60 | Weeks 1–3 |
| Unit test project (5+ tests) with screenshots | 3 | 10 (with below) | Week 3 |
| Debugging reflection with **Visual Studio** debugger screenshots | 3 | | Week 4 |
| Screencast ≤ 10 min, MP4 | 4 | 10 | Week 4 |
| Zipped solution with **.sln**, both projects and data files | Submission | – | 6 Jan |
| Academic declaration form, including AI use | Submission | – | 6 Jan |

## 5. What "Excellent" (80–100%) needs, per criterion

| Criterion | Excellent band asks for |
|---|---|
| Design & Documentation (20) | Correct UML notation; realistic, **regularly updated** board; **consistent commit history**; debugging reflection with screenshots |
| OOP & Design Patterns (20) | Inheritance, polymorphism, encapsulation, interfaces; patterns **applied and justified**; modular structure |
| Data Structures, Persistence & File I/O (20) | Effective collections and generics; **robust** JSON; **detailed, consistent** TXT logs; strong error handling |
| Algorithms, Error Handling & Code Quality (20) | Search and sort **correct on real data**; strong exception handling; clean, commented, modular code |
| Testing (10) | 5+ **meaningful** tests, all passing; debugging reflection with screenshots of debugging tools |
| Screencast (10) | Detailed demonstration of **all** required functionality |

## 6. Current state of the repository (gap analysis, 11 Dec 2026)

| Item | Status | Action needed |
|---|---|---|
| `TaskTracker/Program.cs` | **Empty** | All of FR1–FR10 still to build |
| Test project | 1 empty template test; **no reference to the app project** | Add a project reference so tests can use the app's classes |
| Target framework **`net11.0`** | ⚠️ Risk | .NET 11 is a preview release. The marker's or university's Visual Studio may not open it. **Change both projects to `net8.0`** (or `net10.0`). |
| Solution file **`TaskTracker.slnx`** | ⚠️ Risk | The brief says the zip "must include **.sln** file". Create a classic `.sln` (`dotnet new sln --format sln`), or check with your tutor that `.slnx` is accepted. |
| `.idea` folder (JetBrains Rider) | ⚠️ Note | The debugging reflection must show **Visual Studio's** debugging tools, so do that part in Visual Studio. Add `.idea/` to `.gitignore`. |
| README.md | Missing | Week 4 (start it earlier and update it as you go) |
| UML | Missing | Week 1 |

## 7. Risks and how to reduce them

| Risk | Impact | Mitigation |
|---|---|---|
| Starting coding late | Rushed code and documentation | Follow the sprint plan; build features in small committed steps |
| Christmas in Week 2 | Lost days | Work ahead in Week 1 |
| Week 4 is only 4 days | Screencast rushed | Draft the screencast script in Week 3; record by 5 Jan |
| Unsupported framework or solution format | Marker cannot run the project | Fix `net11.0` and `.slnx` this week |
| Commit history all at the end | Lower Design & Documentation marks | Commit after every session |
| AI use not declared | Academic misconduct | Declare it on the Canvas form; understand every line you submit |

## 8. Next steps (rest of Week 1)

1. Fix the project setup: target `net8.0`, add a `.sln`, reference the app from the test project, ignore `.idea/`. Commit.
2. Issue #2: draw the UML class diagram.
3. Issue #3: draw a sequence diagram for "create a task".
4. Issue #4: write the model classes and interfaces. Commit after each class or two.
5. Issue #6: add the TXT logger.
6. Log every session in `WORKLOG.md` and move the cards on the board.
