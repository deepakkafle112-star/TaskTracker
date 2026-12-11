using System.Text.Json.Serialization;

namespace TaskTracker.Models;

/// <summary>A defect to fix. Has a severity from 1 (cosmetic) to 5 (system down).</summary>
public sealed class BugTask : TaskItem
{
    public const int MinSeverity = 1;
    public const int MaxSeverity = 5;

    /// <summary>Used by the JSON serializer.</summary>
    public BugTask() { }

    public BugTask(string id, string title, string description, DateTime dueDate,
                   Priority priority, string assignee, DateTime createdAt, int severity)
        : base(id, title, description, dueDate, priority, assignee, createdAt)
    {
        Severity = ValidateSeverity(severity);
    }

    [JsonInclude] public int Severity { get; private set; } = 3;

    [JsonIgnore] public override TaskKind Kind => TaskKind.Bug;
    [JsonIgnore] public override string TypeLabel => "Bug";
    public override string GetExtraDetails() => $"Severity {Severity}/{MaxSeverity}";

    /// <summary>Bugs are more urgent than other tasks with the same priority, scaled by severity.</summary>
    public override int CalculateUrgency(DateTime today)
    {
        int score = base.CalculateUrgency(today);
        return score == 0 ? 0 : score + Severity * 3;
    }

    public void ChangeSeverity(int severity) => Severity = ValidateSeverity(severity);

    public override bool IsValid(out string reason)
    {
        if (!base.IsValid(out reason))
            return false;
        if (Severity < MinSeverity || Severity > MaxSeverity)
        {
            reason = $"severity {Severity} is outside {MinSeverity}-{MaxSeverity}";
            return false;
        }
        return true;
    }

    private static int ValidateSeverity(int severity)
    {
        if (severity < MinSeverity || severity > MaxSeverity)
            throw new ArgumentOutOfRangeException(nameof(severity), severity,
                $"Severity must be between {MinSeverity} and {MaxSeverity}.");
        return severity;
    }
}
