namespace TaskTracker.Interfaces;

/// <summary>Anything stored in a repository must have a unique ID.</summary>
public interface IEntity
{
    string Id { get; }
}
