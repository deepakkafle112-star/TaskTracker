using System.Text.Json.Serialization;
using TaskTracker.Interfaces;

namespace TaskTracker.Models;

/// <summary>
/// Abstract base class for every kind of task.
/// It holds the shared data and rules; the subclasses (StandardTask, BugTask,
/// FeatureTask) override the polymorphic members TypeLabel, GetExtraDetails
/// and CalculateUrgency.
/// Properties have private setters so the only way to change a task is
/// through methods that validate the change (encapsulation).
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "taskType")]
[JsonDerivedType(typeof(StandardTask), "standard")]
[JsonDerivedType(typeof(BugTask), "bug")]
[JsonDerivedType(typeof(FeatureTask), "feature")]
public abstract class TaskItem : IEntity
{
    public const int MaxTitleLength = 80;
    public const string DefaultAssignee = "Unassigned";

    /// <summary>Used only by the JSON serializer when loading from file.</summary>
    protected TaskItem() { }

    protected TaskItem(string id, string title, string description, DateTime dueDate,
                       Priority priority, string assignee, DateTime createdAt)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("A task must have an ID.", nameof(id));

        Id = id.Trim();
        Title = ValidateTitle(title);
        Description = description?.Trim() ?? string.Empty;
        DueDate = DateOnlyValue(dueDate);
        Priority = ValidatePriority(priority);
        Assignee = NormaliseAssignee(assignee);
        Status = WorkStatus.ToDo;
        CreatedAt = createdAt;
    }

    [JsonInclude] public string Id { get; private set; } = string.Empty;
    [JsonInclude] public string Title { get; private set; } = string.Empty;
    [JsonInclude] public string Description { get; private set; } = string.Empty;
    [JsonInclude] public DateTime DueDate { get; private set; }
    [JsonInclude] public Priority Priority { get; private set; } = Priority.Medium;
    [JsonInclude] public string Assignee { get; private set; } = DefaultAssignee;
    [JsonInclude] public WorkStatus Status { get; private set; } = WorkStatus.ToDo;
    [JsonInclude] public DateTime CreatedAt { get; private set; }
    [JsonInclude] public DateTime? CompletedAt { get; private set; }

    /// <summary>Which subclass this is.</summary>
    [JsonIgnore] public abstract TaskKind Kind { get; }

    /// <summary>Short label shown in tables, e.g. "Bug".</summary>
    [JsonIgnore] public abstract string TypeLabel { get; }

    /// <summary>Subclass-specific details, e.g. a bug's severity.</summary>
    public abstract string GetExtraDetails();

    /// <summary>
    /// A score used by the "most urgent first" sort. Higher means more urgent.
    /// Subclasses can override it (BugTask adds its severity).
    /// </summary>
    public virtual int CalculateUrgency(DateTime today)
    {
        if (Status == WorkStatus.Done)
            return 0;

        int score = (int)Priority * 10;
        int daysLeft = DaysUntilDue(today);

        if (daysLeft < 0)
            score += 40;                         // overdue
        else if (daysLeft <= 14)
            score += 14 - daysLeft;              // the closer, the more urgent

        if (Status == WorkStatus.InProgress)
            score += 5;

        return score;
    }

    public bool IsOverdue(DateTime today) =>
        Status != WorkStatus.Done && DueDate < today.Date;

    /// <summary>True if the task is not done and is due between today and today + days.</summary>
    public bool IsDueWithin(DateTime today, int days) =>
        Status != WorkStatus.Done && DueDate >= today.Date && DueDate <= today.Date.AddDays(days);

    /// <summary>Negative when the task is overdue.</summary>
    public int DaysUntilDue(DateTime today) => (DueDate - today.Date).Days;

    /// <summary>Moves the task to a new status. Records the completion time when it is done.</summary>
    public void ChangeStatus(WorkStatus newStatus, DateTime changedAt)
    {
        if (!Enum.IsDefined(newStatus))
            throw new ArgumentOutOfRangeException(nameof(newStatus), newStatus, "Unknown status.");
        if (newStatus == Status)
            throw new InvalidOperationException($"Task {Id} is already '{newStatus.ToDisplayString()}'.");

        Status = newStatus;
        CompletedAt = newStatus == WorkStatus.Done ? changedAt : null;
    }

    /// <summary>
    /// Changes any of the editable fields. A null argument means "keep the current value".
    /// Everything is validated before anything changes, so a bad value leaves the task untouched.
    /// </summary>
    public void UpdateDetails(string? title = null, string? description = null, DateTime? dueDate = null,
                              Priority? priority = null, string? assignee = null)
    {
        string newTitle = title is null ? Title : ValidateTitle(title);
        Priority newPriority = priority is null ? Priority : ValidatePriority(priority.Value);

        Title = newTitle;
        Priority = newPriority;
        if (description is not null) Description = description.Trim();
        if (dueDate is not null) DueDate = DateOnlyValue(dueDate.Value);
        if (assignee is not null) Assignee = NormaliseAssignee(assignee);
    }

    /// <summary>
    /// Checks data that came from a file, where the constructor's checks did not run.
    /// Subclasses extend this with their own rules.
    /// </summary>
    public virtual bool IsValid(out string reason)
    {
        if (string.IsNullOrWhiteSpace(Id)) { reason = "missing ID"; return false; }
        if (string.IsNullOrWhiteSpace(Title)) { reason = "missing title"; return false; }
        if (!Enum.IsDefined(Priority)) { reason = $"unknown priority '{Priority}'"; return false; }
        if (!Enum.IsDefined(Status)) { reason = $"unknown status '{Status}'"; return false; }
        if (DueDate == default) { reason = "missing due date"; return false; }

        reason = string.Empty;
        return true;
    }

    public override string ToString() => $"{Id} [{TypeLabel}] {Title}";

    protected static string ValidateTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty.", nameof(title));

        string trimmed = title.Trim();
        if (trimmed.Length > MaxTitleLength)
            throw new ArgumentException($"Title cannot be longer than {MaxTitleLength} characters.", nameof(title));

        return trimmed;
    }

    private static Priority ValidatePriority(Priority priority)
    {
        if (!Enum.IsDefined(priority))
            throw new ArgumentOutOfRangeException(nameof(priority), priority, "Unknown priority.");
        return priority;
    }

    // Due dates are calendar days, so the time and time zone are dropped.
    // Otherwise the JSON would store e.g. "+05:45" and the date could shift
    // by a day when the file is opened on a computer in another time zone.
    private static DateTime DateOnlyValue(DateTime value) =>
        DateTime.SpecifyKind(value.Date, DateTimeKind.Unspecified);

    private static string NormaliseAssignee(string? assignee) =>
        string.IsNullOrWhiteSpace(assignee) ? DefaultAssignee : assignee.Trim();
}
