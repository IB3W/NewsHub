
using System.Collections;

namespace NewsHub
{   // Represents a bounded history of items with a fixed capacity (the oldest is dropped when full)
    public class BoundedHistory<T> : IEnumerable<T>
    {
        private readonly Queue<T> _items = new();

        public int Capacity { get; }
        public int Count => _items.Count;

        public BoundedHistory(int capacity)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
            Capacity = capacity;
        }

        public void Add(T item)
        {
            _items.Enqueue(item);
            if (_items.Count > Capacity)
                _items.Dequeue();
        }

        public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
