using System.Text.Json.Serialization;

namespace TaskTracker.Models;

/// <summary>New functionality, sized in story points.</summary>
public sealed class FeatureTask : TaskItem
{
    public const int MinStoryPoints = 1;
    public const int MaxStoryPoints = 21;

    /// <summary>Used by the JSON serializer.</summary>
    public FeatureTask() { }

    public FeatureTask(string id, string title, string description, DateTime dueDate,
                       Priority priority, string assignee, DateTime createdAt, int storyPoints)
        : base(id, title, description, dueDate, priority, assignee, createdAt)
    {
        StoryPoints = ValidateStoryPoints(storyPoints);
    }

    [JsonInclude] public int StoryPoints { get; private set; } = 3;

    [JsonIgnore] public override TaskKind Kind => TaskKind.Feature;
    [JsonIgnore] public override string TypeLabel => "Feature";
    public override string GetExtraDetails() => $"{StoryPoints} story point(s)";

    public override bool IsValid(out string reason)
    {
        if (!base.IsValid(out reason))
            return false;
        if (StoryPoints < MinStoryPoints || StoryPoints > MaxStoryPoints)
        {
            reason = $"story points {StoryPoints} are outside {MinStoryPoints}-{MaxStoryPoints}";
            return false;
        }
        return true;
    }

    private static int ValidateStoryPoints(int points)
    {
        if (points < MinStoryPoints || points > MaxStoryPoints)
            throw new ArgumentOutOfRangeException(nameof(points), points,
                $"Story points must be between {MinStoryPoints} and {MaxStoryPoints}.");
        return points;
    }
}
