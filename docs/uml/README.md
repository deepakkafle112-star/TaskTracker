# UML design

The design for the Task & Project Tracker, drawn as Mermaid diagrams.
These files were generated with AI assistance (Claude) and then reviewed.

| File | Diagram | Issue |
|------|---------|-------|
| `class-diagram.mmd` | Class diagram: interfaces, the `TaskItem` hierarchy, services, patterns | #2 |
| `sequence-create-task.mmd` | Sequence: creating a task (validation, factory, log, save) | #3 |
| `sequence-update-status.mmd` | Sequence: updating a task's status (binary search by ID, not-found path) | #3 |
| `uml-viewer.html` | Opens all three diagrams in a browser | |

## How to view

- Open `uml-viewer.html` in a browser (needs internet to load Mermaid), or
- paste a `.mmd` file into <https://mermaid.live> and export PNG/SVG for the report.
- GitHub also renders Mermaid inside Markdown code blocks.

## Design notes

- **Inheritance and polymorphism:** `StandardTask`, `BugTask` and `FeatureTask` extend the abstract `TaskItem`; `BugTask` overrides `CalculateUrgency`.
- **Patterns:** Repository (`IRepository<T>`), Factory (`TaskItemFactory`), Strategy (`ISortStrategy<T>`), Singleton (`FileLogger`).
- **Dependency injection:** `TaskService` depends on interfaces only, so tests can pass in fakes.

## Status

The class diagram is the planned design. Built so far: models and interfaces (#4), `FileLogger` and `AppPaths` (#6).
The other classes are added in later sessions, following the schedule in `WORKLOG.md`.
