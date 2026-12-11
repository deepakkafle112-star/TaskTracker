namespace TaskTracker.Interfaces;

/// <summary>
/// Generic in-memory collection of entities (Repository pattern).
/// The service talks to this interface, not to a concrete collection.
/// </summary>
public interface IRepository<T> where T : class, IEntity
{
    int Count { get; }

    /// <summary>Adds an item. Throws DuplicateIdException if the ID is already used.</summary>
    void Add(T item);

    bool Remove(string id);

    T? GetById(string id);

    bool Exists(string id);

    IReadOnlyList<T> GetAll();

    void Clear();
}
