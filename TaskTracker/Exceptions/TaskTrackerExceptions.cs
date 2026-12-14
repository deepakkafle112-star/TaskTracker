namespace TaskTracker.Exceptions;

/// <summary>Base class for errors the application expects and can explain to the user.</summary>
public class TaskTrackerException : Exception
{
    public TaskTrackerException(string message) : base(message) { }
    public TaskTrackerException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>Thrown when an item is added with an ID that already exists.</summary>
public class DuplicateIdException : TaskTrackerException
{
    public DuplicateIdException(string id)
        : base($"An item with ID '{id}' already exists. IDs must be unique.")
    {
        Id = id;
    }

    public string Id { get; }
}

/// <summary>Thrown when no task has the requested ID.</summary>
public class TaskNotFoundException : TaskTrackerException
{
    public TaskNotFoundException(string id)
        : base($"No task found with ID '{id}'.")
    {
        Id = id;
    }

    public string Id { get; }
}

/// <summary>Thrown when data cannot be read from or written to disk.</summary>
public class DataStoreException : TaskTrackerException
{
    public DataStoreException(string message, Exception inner) : base(message, inner) { }
}
