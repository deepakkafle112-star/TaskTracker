namespace TaskTracker.Interfaces;

/// <summary>Loads and saves a list of items to permanent storage.</summary>
public interface IDataStore<T>
{
    /// <summary>Where the data lives, e.g. a file path. Used in messages and logs.</summary>
    string Location { get; }

    /// <summary>
    /// A message about a problem found by the last Load() (missing or corrupt file),
    /// or null if it loaded cleanly. Lets the UI tell the user, not just the log.
    /// </summary>
    string? LastLoadProblem { get; }

    IReadOnlyList<T> Load();

    void Save(IEnumerable<T> items);
}
