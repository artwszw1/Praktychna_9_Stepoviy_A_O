using System.Collections;

namespace Praktuchna_9_Stepoviy.Models;

// ═══════════════════════════════════════════════════════
// УЗАГАЛЬНЕНИЙ РЕПОЗИТОРІЙ (Generic Repository)
// ═══════════════════════════════════════════════════════

/// <summary>
/// Узагальнений інтерфейс репозиторію — описує CRUD для будь-якої сутності T.
/// </summary>
public interface IRepository<T> where T : class
{
    void Add(T item);
    bool Remove(string key);
    T? FindByKey(string key);
    IReadOnlyList<T> GetAll();
    int Count { get; }
}

/// <summary>
/// Узагальнений репозиторій з підтримкою ключа через Func&lt;T, string&gt;.
/// Реалізує IEnumerable&lt;T&gt; для роботи в foreach.
/// </summary>
public class Repository<T> : IRepository<T>, IEnumerable<T> where T : class
{
    private readonly List<T> _items = new();
    private readonly Func<T, string> _keySelector;

    public Repository(Func<T, string> keySelector)
    {
        _keySelector = keySelector ?? throw new ArgumentNullException(nameof(keySelector));
    }

    public int Count => _items.Count;

    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var key = _keySelector(item);
        if (_items.Any(x => _keySelector(x) == key))
            throw new InvalidOperationException($"Елемент із ключем '{key}' вже існує.");
        _items.Add(item);
    }

    public bool Remove(string key)
    {
        var item = _items.FirstOrDefault(x => _keySelector(x) == key);
        if (item is null) return false;
        _items.Remove(item);
        return true;
    }

    public T? FindByKey(string key) =>
        _items.FirstOrDefault(x => _keySelector(x) == key);

    public IReadOnlyList<T> GetAll() => _items.AsReadOnly();

    /// <summary>Фільтрація через predicate — повертає новий Repository з відібраними елементами.</summary>
    public Repository<T> Where(Func<T, bool> predicate)
    {
        var result = new Repository<T>(_keySelector);
        foreach (var item in _items.Where(predicate))
            result._items.Add(item);
        return result;
    }

    /// <summary>Сортування за key selector — повертає IReadOnlyList.</summary>
    public IReadOnlyList<T> OrderBy<TKey>(Func<T, TKey> keySelector) =>
        _items.OrderBy(keySelector).ToList().AsReadOnly();

    public IReadOnlyList<T> OrderByDescending<TKey>(Func<T, TKey> keySelector) =>
        _items.OrderByDescending(keySelector).ToList().AsReadOnly();

    public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

// ═══════════════════════════════════════════════════════
// УЗАГАЛЬНЕНИЙ СТЕК (Generic Stack)
// ═══════════════════════════════════════════════════════

/// <summary>
/// Власна реалізація узагальненого стеку на базі масиву (LIFO).
/// Демонструє узагальнені структури даних.
/// </summary>
public class GenericStack<T>
{
    private T[] _data;
    private int _top = -1;

    public GenericStack(int capacity = 16)
    {
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        _data = new T[capacity];
    }

    public int Count => _top + 1;
    public bool IsEmpty => _top == -1;

    public void Push(T item)
    {
        if (_top == _data.Length - 1)
        {
            // Авторозширення (×2)
            var newData = new T[_data.Length * 2];
            Array.Copy(_data, newData, _data.Length);
            _data = newData;
        }
        _data[++_top] = item;
    }

    public T Pop()
    {
        if (IsEmpty) throw new InvalidOperationException("Стек порожній.");
        var item = _data[_top];
        _data[_top--] = default!;
        return item;
    }

    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Стек порожній.");
        return _data[_top];
    }

    public void Clear()
    {
        Array.Clear(_data, 0, Count);
        _top = -1;
    }

    public T[] ToArray()
    {
        var result = new T[Count];
        for (int i = 0; i < Count; i++)
            result[i] = _data[_top - i];
        return result;
    }

    public override string ToString() =>
        $"GenericStack<{typeof(T).Name}>[{Count}]: [{string.Join(", ", ToArray())}]";
}

// ═══════════════════════════════════════════════════════
// УЗАГАЛЬНЕНА ЧЕРГА ПРІОРИТЕТІВ (Priority Queue)
// ═══════════════════════════════════════════════════════

/// <summary>
/// Вузол черги пріоритетів.
/// </summary>
public class PriorityItem<T>
{
    public T Value { get; }
    public int Priority { get; }
    public PriorityItem(T value, int priority) { Value = value; Priority = priority; }
    public override string ToString() => $"[P{Priority}] {Value}";
}

/// <summary>
/// Узагальнена черга пріоритетів (min-heap за пріоритетом).
/// </summary>
public class PriorityQueue<T>
{
    private readonly List<PriorityItem<T>> _heap = new();

    public int Count => _heap.Count;
    public bool IsEmpty => _heap.Count == 0;

    public void Enqueue(T item, int priority)
    {
        _heap.Add(new PriorityItem<T>(item, priority));
        HeapifyUp(_heap.Count - 1);
    }

    public T Dequeue()
    {
        if (IsEmpty) throw new InvalidOperationException("Черга порожня.");
        var top = _heap[0].Value;
        var last = _heap[^1];
        _heap[0] = last;
        _heap.RemoveAt(_heap.Count - 1);
        if (_heap.Count > 0) HeapifyDown(0);
        return top;
    }

    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Черга порожня.");
        return _heap[0].Value;
    }

    private void HeapifyUp(int i)
    {
        while (i > 0)
        {
            int parent = (i - 1) / 2;
            if (_heap[i].Priority >= _heap[parent].Priority) break;
            (_heap[i], _heap[parent]) = (_heap[parent], _heap[i]);
            i = parent;
        }
    }

    private void HeapifyDown(int i)
    {
        int n = _heap.Count;
        while (true)
        {
            int smallest = i, l = 2 * i + 1, r = 2 * i + 2;
            if (l < n && _heap[l].Priority < _heap[smallest].Priority) smallest = l;
            if (r < n && _heap[r].Priority < _heap[smallest].Priority) smallest = r;
            if (smallest == i) break;
            (_heap[i], _heap[smallest]) = (_heap[smallest], _heap[i]);
            i = smallest;
        }
    }

    public override string ToString() =>
        $"PriorityQueue<{typeof(T).Name}>[{Count}]";
}
