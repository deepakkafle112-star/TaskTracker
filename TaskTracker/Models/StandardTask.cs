using System.Text.Json.Serialization;

namespace TaskTracker.Models;

/// <summary>An ordinary piece of work with no extra fields.</summary>
public sealed class StandardTask : TaskItem
{
    /// <summary>Used by the JSON serializer.</summary>
    public StandardTask() { }

    public StandardTask(string id, string title, string description, DateTime dueDate,
                        Priority priority, string assignee, DateTime createdAt)
        : base(id, title, description, dueDate, priority, assignee, createdAt)
    {
    }

    [JsonIgnore] public override TaskKind Kind => TaskKind.Standard;
    [JsonIgnore] public override string TypeLabel => "Task";
    public override string GetExtraDetails() => "-";
}
