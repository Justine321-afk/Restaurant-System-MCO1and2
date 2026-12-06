using System;

namespace Libraries // Custom-built Libraries from scratch, without using System.Collections.Generic
{
    public class MyList<T> // MyList for storing array-based values
    {
        private T[] items;
        private int count;

        public int Count => count;
        public bool IsEmpty => count == 0;

        public MyList()
        {
            items = new T[4];
            count = 0;
        }

        private void Resize()
        {
            T[] newItems = new T[items.Length * 2];

            for (int i = 0; i < count; i++)
            {
                newItems[i] = items[i];
            }

            items = newItems;
        }

        public void Add(T item)
        {
            if (count == items.Length)
            {
                Resize();
            }

            items[count] = item;
            count++;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= count)
            {
                throw new IndexOutOfRangeException("Invalid List Index.");
            }

            return items[index];
        }

        public bool Contains(T item)
        {
            for (int i = 0; i < count; i++)
            {
                if (Equals(items[i], item))
                {
                    return true;
                }
            }

            return false;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= count)
            {
                throw new IndexOutOfRangeException("Invalid List Index.");
            }

            for (int i = index; i < count - 1; i++)
            {
                items[i] = items[i + 1];
            }

            count--;
            items[count] = default!;
        }

        public void Clear()
        {
            for (int i = 0; i < count; i++)
            {
                items[i] = default!;
            }

            count = 0;
        }
    }

    public class MyStack<T>
    {
        private T[] items;
        private int top;

        public int Count => top;
        public bool IsEmpty => top == 0;

        public MyStack()
        {
            items = new T[4];
            top = 0;
        }

        private void Resize()
        {
            T[] newItems = new T[items.Length * 2];

            for (int i = 0; i < top; i++)
            {
                newItems[i] = items[i];
            }

            items = newItems;
        }

        public void Push(T item)
        {
            if (top == items.Length)
            {
                Resize();
            }

            items[top] = item;
            top++;
        }

        public T Pop()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Stack Underflow: Stack is empty.");
            }

            top--;

            T item = items[top];
            items[top] = default!;
            return item;
        }

        public T Peek()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Stack is Empty.");
            }

            return items[top - 1];
        }
    }

    public class MyQueue<T> // Used for adding Queues to the System
    {
        private T[] items;
        private int front;
        private int rear;
        private int count;

        public int Capacity => items.Length;
        public int Count => count;

        public bool IsEmpty => count == 0;
        public bool IsFull => count == Capacity;

        public MyQueue(int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentException("Capacity must be greater than zero.");
            }

            items = new T[capacity];

            front = 0;
            rear = 0;
            count = 0;
        }

        public void Enqueue(T item)
        {
            if (IsFull)
            {
                throw new InvalidOperationException("Queue Overflow: Queue is full.");
            }

            items[rear] = item;

            rear++;
            count++;
        }

        public T Dequeue()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Queue Underflow: Queue is empty.");
            }

            T item = items[front];

            for (int i = 1; i < count; i++)
            {
                items[i - 1] = items[i];
            }

            count--;
            items[count] = default!;
            front = 0;
            rear = count;

            return item;
        }

        public T Peek()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Queue is Empty.");
            }

            return items[front];
        }
    }

    public class MyPriorityQueue<T> where T : IComparable<T> // Used for adding a Priority in a Queue in the System
    {
        private T[] items;
        private int count;

        public int Count => count;
        public bool IsEmpty => count == 0;

        public MyPriorityQueue()
        {
            items = new T[4];
            count = 0;
        }

        private void Resize()
        {
            T[] newItems = new T[items.Length * 2];

            for (int i = 0; i < count; i++)
            {
                newItems[i] = items[i];
            }

            items = newItems;
        }

        public void Enqueue(T item)
        {
            if (count == items.Length)
            {
                Resize();
            }

            items[count] = item;

            HeapifyUp(count);

            count++;
        }

        public T Dequeue()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Priority Queue is Empty.");
            }

            T item = items[0];

            count--;
            items[0] = items[count];
            items[count] = default!;

            if (count > 0)
            {
                HeapifyDown(0);
            }

            return item;
        }

        public T Peek()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Priority Queue is Empty.");
            }

            return items[0];
        }

        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;

                if (items[index].CompareTo(items[parent]) >= 0)
                {
                    break;
                }

                Swap(index, parent);

                index = parent;
            }
        }

        private void HeapifyDown(int index)
        {
            while (true)
            {
                int left = (index * 2) + 1;
                int right = (index * 2) + 2;

                int smallest = index;

                if (left < count &&
                    items[left].CompareTo(items[smallest]) < 0)
                {
                    smallest = left;
                }

                if (right < count &&
                    items[right].CompareTo(items[smallest]) < 0)
                {
                    smallest = right;
                }

                if (smallest == index)
                {
                    break;
                }

                Swap(index, smallest);

                index = smallest;
            }
        }

        private void Swap(int first, int second)
        {
            T temporary = items[first];

            items[first] = items[second];
            items[second] = temporary;
        }
    }

    public class MySet<T> // Used to add unique IDs to a specific object
    {
        private T[] items;
        private int count;

        public int Count => count;
        public bool IsEmpty => count == 0;

        public MySet()
        {
            items = new T[4];
            count = 0;
        }

        private void Resize()
        {
            T[] newItems = new T[items.Length * 2];

            for (int i = 0; i < count; i++)
            {
                newItems[i] = items[i];
            }

            items = newItems;
        }

        public bool Contains(T item)
        {
            for (int i = 0; i < count; i++)
            {
                if (Equals(items[i], item))
                {
                    return true;
                }
            }

            return false;
        }

        public bool Add(T item)
        {
            if (Contains(item))
            {
                return false;
            }

            if (count == items.Length)
            {
                Resize();
            }

            items[count] = item;
            count++;

            return true;
        }

        public bool Remove(T item)
        {
            for (int i = 0; i < count; i++)
            {
                if (Equals(items[i], item))
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        items[j] = items[j + 1];
                    }

                    count--;

                    items[count] = default!;

                    return true;
                }
            }

            return false;
        }
    }

    public class MyMap<TKey, TValue> // Used to lookup any data matching it's own value
    {
        private TKey[] keys;
        private TValue[] values;
        private int count;

        public int Count => count;
        public bool IsEmpty => count == 0;

        public MyMap()
        {
            keys = new TKey[4];
            values = new TValue[4];

            count = 0;
        }

        private void Resize()
        {
            TKey[] newKeys = new TKey[keys.Length * 2];
            TValue[] newValues = new TValue[values.Length * 2];

            for (int i = 0; i < count; i++)
            {
                newKeys[i] = keys[i];
                newValues[i] = values[i];
            }

            keys = newKeys;
            values = newValues;
        }

        public bool ContainsKey(TKey key)
        {
            for (int i = 0; i < count; i++)
            {
                if (Equals(keys[i], key))
                {
                    return true;
                }
            }

            return false;
        }

        public void Add(TKey key, TValue value)
        {
            if (ContainsKey(key))
            {
                throw new ArgumentException("A key with the same value already exists.");
            }

            if (count == keys.Length)
            {
                Resize();
            }

            keys[count] = key;
            values[count] = value;

            count++;
        }

        public TValue Get(TKey key)
        {
            for (int i = 0; i < count; i++)
            {
                if (Equals(keys[i], key))
                {
                    return values[i];
                }
            }

            throw new KeyNotFoundException("The specified key was not found.");
        }

        public void Set(TKey key, TValue value)
        {
            for (int i = 0; i < count; i++)
            {
                if (Equals(keys[i], key))
                {
                    values[i] = value;
                    return;
                }
            }

            throw new KeyNotFoundException("The specified key was not found.");
        }

        public bool Remove(TKey key)
        {
            for (int i = 0; i < count; i++)
            {
                if (Equals(keys[i], key))
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        keys[j] = keys[j + 1];
                        values[j] = values[j + 1];
                    }

                    count--;

                    keys[count] = default!;
                    values[count] = default!;

                    return true;
                }
            }

            return false;
        }
    }
}
