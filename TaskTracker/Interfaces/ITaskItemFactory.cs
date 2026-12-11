using TaskTracker.Models;

namespace TaskTracker.Interfaces;

/// <summary>Creates the right TaskItem subclass for a draft (Factory pattern).</summary>
public interface ITaskItemFactory
{
    TaskItem Create(string id, TaskDraft draft, DateTime createdAt);
}
