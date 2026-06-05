using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_8NurAd
{
    public class ChildList<T> : IEnumerable<T>
    {
        private T[] _items;
        private int _count;
        private int _capacity;
        public ChildList(int initialCapacity = 4)
        {
            if (initialCapacity < 0)
                throw new ArgumentOutOfRangeException(nameof(initialCapacity),
                    "Начальная емкость должна быть положительной");
            _capacity = initialCapacity;
            _items = new T[initialCapacity];
            _count = 0;
        }
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException(nameof(index),
                        $"Индекс должен быть в диапазоне [0, {_count - 1}]");
                return _items[index];
            }
            set
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException(nameof(index),
                        $"Индекс должен быть в диапазоне [0, {_count - 1}]");
                _items[index] = value;
            }
        }
        public int Count => _count;
        public int Capacity => _capacity;
        public void EnsureCapacity(int newCapacity)
        {
            T[] newItems = new T[newCapacity];
            for (int i = 0; i < _count; i++)
            {
                newItems[i] = _items[i];
            }
            _capacity = newCapacity;
            _items = newItems;
        }
        public void Add(T item)
        {
            if (_count == _capacity)
            {
                EnsureCapacity(_capacity * 2);
            }
            _items[_count] = item;
            _count++;
        }
        public void Insert(int index, T item)
        {
            if (index < 0 || index >= _count)
                throw new ArgumentOutOfRangeException(nameof(index),
                    $"Индекс должен быть в диапазоне [0, {_count}]");
            if (_count == _capacity)
            {
                EnsureCapacity(_capacity * 2);
            }

            for (int i = _count; i > index; i--)
            {
                _items[i] = _items[i - 1];
            }
            _items[index] = item;
            _count++;
        }
        public void AddRange(ChildList<T> otherList)
        {
            if (otherList == null)
                throw new ArgumentNullException(nameof(otherList),
                    "Лист пустой");

            for (int i = 0; i < otherList.Count; i++)
            {
                Add(otherList[i]);
            }
        }
        public void InsertRange(int index, ChildList<T> otherList)
        {
            if (otherList == null)
                throw new ArgumentNullException(nameof(otherList),
                    "Лист пустой");
            if (index < 0 || index > _count)
                throw new ArgumentOutOfRangeException(nameof(index),
                    $"Индекс должен быть в диапазоне [0, {_count}]");

            int neededSpace = _count + otherList.Count;
            while (_capacity < neededSpace)
            {
                EnsureCapacity(_capacity * 2);
            }

            for (int i = _count - 1; i >= index; i--)
            {
                _items[i + otherList.Count] = _items[i];
            }

            for (int i = 0; i < otherList.Count; i++)
            {
                _items[index + i] = otherList[i];
            }
            _count += otherList.Count;
        }
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= _count)
                throw new ArgumentOutOfRangeException(nameof(index),
                    $"Индекс должен быть в диапазоне [0, {_count - 1}]");

            for (int i = index; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }
            _items[_count - 1] = default(T);
            _count--;
        }
        public void RemoveLast()
        {
            if (_count == 0)
                throw new InvalidOperationException("Список пуст, нельзя удалить последний элемент");
            RemoveAt(_count - 1);
        }
        public void RemoveRange(int firstIndex, int secondIndex)
        {
            if (firstIndex < 0 || firstIndex >= _count)
                throw new ArgumentOutOfRangeException(nameof(firstIndex),
                    $"Начальный индекс должен быть в диапазоне [0, {_count - 1}]");
            if (secondIndex < 0 || secondIndex >= _count)
                throw new ArgumentOutOfRangeException(nameof(secondIndex),
                    $"Конечный индекс должен быть в диапазоне [0, {_count - 1}]");
            if (firstIndex > secondIndex)
                throw new ArgumentException("Начальный индекс не может быть больше конечного");

            int rangeCount = secondIndex - firstIndex + 1;
            for (int i = secondIndex + 1; i < _count; i++)
            {
                _items[i - rangeCount] = _items[i];
            }

            for (int i = _count - rangeCount; i < _count; i++)
            {
                _items[i] = default(T);
            }
            _count -= rangeCount;
        }
        public void Clear()
        {
            for (int i = 0; i < _count; i++)
            {
                _items[i] = default(T);
            }
            _count = 0;
        }
        public void Print()
        {
            Console.Write("[");
            for (int i = 0; i < _count; i++)
            {
                Console.Write(_items[i]);
                if (i < _count - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine("]");
        }
        public T Find(Predicate<T> match)
        {
            if (match == null)
                throw new ArgumentNullException(nameof(match), "Условие поиска не может быть null");

            for (int i = 0; i < _count; i++)
            {
                if (match(_items[i]))
                    return _items[i];
            }
            return default(T);
        }
        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < _count; i++)
            {
                yield return _items[i];
            }
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        public void Sort(int index)
        {
            if (_count <= 1) return;

            if (index == 1)
            {
                for (int i = 0; i < _count - 1; i++)
                {
                    for (int j = 0; j < _count - i - 1; j++)
                    {
                        if (Comparer<T>.Default.Compare(_items[j], _items[j + 1]) > 0)
                        {
                            T temp = _items[j];
                            _items[j] = _items[j + 1];
                            _items[j + 1] = temp;
                        }
                    }
                }
            }
            else if (index == 0)
            {
                for (int i = 0; i < _count - 1; i++)
                {
                    for (int j = 0; j < _count - i - 1; j++)
                    {
                        if (Comparer<T>.Default.Compare(_items[j], _items[j + 1]) < 0)
                        {
                            T temp = _items[j];
                            _items[j] = _items[j + 1];
                            _items[j + 1] = temp;
                        }
                    }
                }
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(index),
                    "Индекс должен быть 0 (по убыванию) или 1 (по возрастанию)");
            }
        }
        public void Reverse()
        {
            for (int i = 0; i < _count / 2; i++)
            {
                T temp = _items[i];
                _items[i] = _items[_count - 1 - i];
                _items[_count - 1 - i] = temp;
            }
        }
        public void Distinct()
        {
            if (_count <= 1) return;

            int newCount = 0;
            T[] newItems = new T[_capacity];

            for (int i = 0; i < _count; i++)
            {
                bool isDuplicate = false;

                for (int j = 0; j < newCount; j++)
                {
                    if (Equals(_items[i], newItems[j]))
                    {
                        isDuplicate = true;
                        break;
                    }
                }

                if (!isDuplicate)
                {
                    newItems[newCount] = _items[i];
                    newCount++;
                }
            }

            for (int i = 0; i < _count; i++)
            {
                _items[i] = default(T);
            }

            for (int i = 0; i < newCount; i++)
            {
                _items[i] = newItems[i];
            }

            _count = newCount;
        }
    }
}