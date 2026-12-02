using System.Collections;

namespace Practice.Collections;

/// <summary>
/// Стек на основе массива с автоматическим увеличением ёмкости.
/// </summary>
/// <typeparam name="T">Тип элементов стека.</typeparam>
public class SmartStack<T> : IEnumerable<T>
{
    private const int DefaultCapacity = 4;

    private T[] _items;
    private int _count;

    /// <summary>
    /// Создаёт пустой стек с ёмкостью по умолчанию.
    /// </summary>
    public SmartStack()
        : this(DefaultCapacity)
    {
    }

    /// <summary>
    /// Создаёт пустой стек с указанной ёмкостью.
    /// </summary>
    /// <param name="capacity">Начальная ёмкость.</param>
    public SmartStack(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);

        _items = new T[capacity];
    }

    /// <summary>
    /// Создаёт стек из элементов коллекции, последний элемент становится вершиной.
    /// </summary>
    /// <param name="collection">Исходная коллекция.</param>
    public SmartStack(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        if (collection is ICollection<T> sizedCollection)
        {
            _items = new T[sizedCollection.Count];
            sizedCollection.CopyTo(_items, 0);
            _count = sizedCollection.Count;
        }
        else
        {
            _items = new T[DefaultCapacity];
            PushRange(collection);
        }
    }

    /// <summary>
    /// Количество элементов в стеке.
    /// </summary>
    public int Count => _count;

    /// <summary>
    /// Ёмкость стека, то есть длина внутреннего массива.
    /// </summary>
    public int Capacity => _items.Length;

    /// <summary>
    /// Доступ к элементу по глубине: 0 — вершина, Count - 1 — основание.
    /// </summary>
    /// <param name="index">Глубина элемента.</param>
    /// <exception cref="ArgumentOutOfRangeException">Если индекс выходит за границы.</exception>
    public T this[int index]
    {
        get
        {
            CheckIndex(index);

            return _items[_count - 1 - index];
        }
        set
        {
            CheckIndex(index);

            _items[_count - 1 - index] = value;
        }
    }

    /// <summary>
    /// Добавляет элемент на вершину стека.
    /// </summary>
    /// <param name="item">Добавляемый элемент.</param>
    public void Push(T item)
    {
        EnsureCapacity(_count + 1);

        _items[_count] = item;
        _count++;
    }

    /// <summary>
    /// Добавляет элементы коллекции на вершину стека, последний элемент становится вершиной.
    /// </summary>
    /// <param name="collection">Добавляемая коллекция.</param>
    public void PushRange(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        if (collection is ICollection<T> sizedCollection)
        {
            EnsureCapacity(_count + sizedCollection.Count);

            sizedCollection.CopyTo(_items, _count);
            _count += sizedCollection.Count;

            return;
        }

        foreach (var item in collection)
        {
            Push(item);
        }
    }

    /// <summary>
    /// Удаляет элемент с вершины стека и возвращает его.
    /// </summary>
    /// <returns>Элемент с вершины стека.</returns>
    /// <exception cref="InvalidOperationException">Если стек пуст.</exception>
    public T Pop()
    {
        if (_count == 0)
        {
            throw new InvalidOperationException("Стек пуст.");
        }

        _count--;

        var item = _items[_count];
        _items[_count] = default!;

        return item;
    }

    /// <summary>
    /// Возвращает элемент с вершины стека без удаления.
    /// </summary>
    /// <returns>Элемент с вершины стека.</returns>
    /// <exception cref="InvalidOperationException">Если стек пуст.</exception>
    public T Peek()
    {
        if (_count == 0)
        {
            throw new InvalidOperationException("Стек пуст.");
        }

        return _items[_count - 1];
    }

    /// <summary>
    /// Проверяет наличие элемента в стеке.
    /// </summary>
    /// <param name="item">Искомый элемент.</param>
    /// <returns>True, если элемент найден.</returns>
    public bool Contains(T item)
    {
        var comparer = EqualityComparer<T>.Default;

        for (var i = 0; i < _count; i++)
        {
            if (comparer.Equals(_items[i], item))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Возвращает перечислитель от вершины стека к основанию.
    /// </summary>
    /// <returns>Перечислитель элементов.</returns>
    public IEnumerator<T> GetEnumerator()
    {
        for (var i = _count - 1; i >= 0; i--)
        {
            yield return _items[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private void CheckIndex(int index)
    {
        if ((index < 0) || (index >= _count))
        {
            throw new ArgumentOutOfRangeException(nameof(index), index, "Индекс выходит за границы стека.");
        }
    }

    private void EnsureCapacity(int requiredCapacity)
    {
        if (requiredCapacity <= _items.Length)
        {
            return;
        }

        var newCapacity = _items.Length == 0 ? DefaultCapacity : _items.Length * 2;

        while (newCapacity < requiredCapacity)
        {
            newCapacity *= 2;
        }

        var newItems = new T[newCapacity];
        Array.Copy(_items, newItems, _count);
        _items = newItems;
    }
}