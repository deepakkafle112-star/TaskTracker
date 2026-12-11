namespace TaskTracker.Models;

/// <summary>
/// The user's input for a new task, before it has an ID.
/// Passed to the factory, which decides which TaskItem subclass to build.
/// </summary>
/// <param name="Kind">Which kind of task to create.</param>
/// <param name="Title">Short name of the task (required).</param>
/// <param name="Description">Optional longer description.</param>
/// <param name="DueDate">The deadline.</param>
/// <param name="Priority">How important the task is.</param>
/// <param name="Assignee">Who is doing the task.</param>
/// <param name="Severity">Only used for bugs (1-5).</param>
/// <param name="StoryPoints">Only used for features (1-21).</param>
public sealed record TaskDraft(
    TaskKind Kind,
    string Title,
    string Description,
    DateTime DueDate,
    Priority Priority,
    string Assignee,
    int Severity = 3,
    int StoryPoints = 3);
