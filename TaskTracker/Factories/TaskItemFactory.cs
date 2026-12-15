using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Factories;

/// <summary>
/// Factory pattern: the only place that knows which subclass matches each TaskKind.
/// Adding a new kind of task means adding one case here; the menu and the service do not change.
/// </summary>
public sealed class TaskItemFactory : ITaskItemFactory
{
    public TaskItem Create(string id, TaskDraft draft, DateTime createdAt)
    {
        ArgumentNullException.ThrowIfNull(draft);

        return draft.Kind switch
        {
            TaskKind.Standard => new StandardTask(id, draft.Title, draft.Description, draft.DueDate,
                                                  draft.Priority, draft.Assignee, createdAt),
            TaskKind.Bug => new BugTask(id, draft.Title, draft.Description, draft.DueDate,
                                        draft.Priority, draft.Assignee, createdAt, draft.Severity),
            TaskKind.Feature => new FeatureTask(id, draft.Title, draft.Description, draft.DueDate,
                                                draft.Priority, draft.Assignee, createdAt, draft.StoryPoints),
            _ => throw new ArgumentOutOfRangeException(nameof(draft), draft.Kind, "Unknown task kind.")
        };
    }
}
