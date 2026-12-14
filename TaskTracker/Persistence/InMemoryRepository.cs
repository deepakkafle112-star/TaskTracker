using TaskTracker.Exceptions;
using TaskTracker.Interfaces;

namespace TaskTracker.Persistence;

/// <summary>
/// Generic repository backed by a Dictionary, so ID look-ups and the
/// duplicate check are O(1). IDs are compared without case ("tsk-0001" = "TSK-0001").
/// </summary>
public sealed class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly Dictionary<string, T> _items = new(StringComparer.OrdinalIgnoreCase);

    public int Count => _items.Count;

    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (string.IsNullOrWhiteSpace(item.Id))
            throw new ArgumentException("Item must have an ID.", nameof(item));
        if (!_items.TryAdd(item.Id, item))
            throw new DuplicateIdException(item.Id);
    }

    public bool Remove(string id) => id is not null && _items.Remove(id.Trim());

    public T? GetById(string id) =>
        id is not null && _items.TryGetValue(id.Trim(), out T? item) ? item : null;

    public bool Exists(string id) => id is not null && _items.ContainsKey(id.Trim());

    public IReadOnlyList<T> GetAll() => _items.Values.ToList();

    public void Clear() => _items.Clear();
}
