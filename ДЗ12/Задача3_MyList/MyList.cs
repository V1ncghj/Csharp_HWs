namespace Задача3;

public class MyList<T>
{
    private T[] _buffer;
    private int _size;
    private int _capacity;

    public MyList()
    {
        _capacity = 4;
        _buffer = new T[_capacity];
        _size = 0;
    }

    public MyList(int cap)
    {
        if (cap < 0)
            throw new ArgumentOutOfRangeException(nameof(cap));

        _capacity = cap;
        _buffer = new T[_capacity];
        _size = 0;
    }

    public int Size => _size;

    public int Capacity
    {
        get => _capacity;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value));

            if (value < _size)
                throw new ArgumentException("Capacity не может быть меньше Size");

            if (value == _capacity)
                return;

            T[] newBuffer = new T[value];
            Array.Copy(_buffer, newBuffer, _size);
            _buffer = newBuffer;
            _capacity = value;
        }
    }

    public void Add(T el)
    {
        if (_size == _capacity)
        {
            int newCapacity = _capacity == 0 ? 4 : _capacity * 2;

            T[] newBuffer = new T[newCapacity];
            Array.Copy(_buffer, newBuffer, _size);
            _buffer = newBuffer;
            _capacity = newCapacity;
        }

        _buffer[_size] = el;
        _size++;
    }

    public void Erase(int idx)
    {
        if (idx < 0 || idx >= _size)
            throw new ArgumentOutOfRangeException(nameof(idx));

        Array.Copy(_buffer, idx + 1, _buffer, idx, _size - idx - 1);
        _size--;
        _buffer[_size] = default;
    }

    public T this[int idx]
    {
        get
        {
            if (idx < 0 || idx >= _size)
                throw new ArgumentOutOfRangeException(nameof(idx));

            return _buffer[idx];
        }
        set
        {
            if (idx < 0 || idx >= _size)
                throw new ArgumentOutOfRangeException(nameof(idx));

            _buffer[idx] = value;
        }
    }
}
