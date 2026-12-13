using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriverCore
{
    public class DriverMaxHeap
    {
        private readonly List<NearestDriver> _items = new();
        private readonly int _capacity;

        public int Count => _items.Count;

        public DriverMaxHeap(int capacity) 
        {
            _capacity = capacity;
        }

        public NearestDriver PeekMax() => _items[0];

        public void Push(NearestDriver item) 
        {
            _items.Add(item);
            SiftUp(_items.Count - 1);
        }

        public NearestDriver PopMax() 
        {
            NearestDriver max = _items[0];
            NearestDriver last = _items[_items.Count - 1];
            _items.RemoveAt(_items.Count - 1);

            if (_items.Count > 0) 
            {
                _items[0] = last;
                SiftDown(0);
            }

            return max;
        }

        public static bool KeyGreater(NearestDriver a, NearestDriver b) 
        {
            if (a.Distance != b.Distance) 
            {
                return a.Distance > b.Distance;
            }
            return a.Id > b.Id;
        }

        public static bool KeyLess(long distance, int id, NearestDriver other) 
        {
            if (distance != other.Distance) return distance < other.Distance;
            return id < other.Id;
        }

        private void SiftUp(int index) 
        {
            while (index > 0) 
            {
                int parent = (index - 1) / 2;

                if (KeyGreater(_items[index], _items[parent]))
                {
                    Swap(index, parent);
                    index = parent;
                }
                else 
                {
                    break;
                }
            }
        }

        private void SiftDown(int index) 
        {
            while (true) 
            {
                int left = 2 * index + 1;

                if (left >= _items.Count) 
                {
                    break;
                }

                int right = 2 * index + 2;
                int largest = index;


                if (left < _items.Count && KeyGreater(_items[left], _items[largest])) 
                {
                    largest = left;
                }

                if (right < _items.Count && KeyGreater(_items[right], _items[largest])) 
                {
                    largest = right;
                }

                if (largest == index) 
                {
                    break;
                }

                Swap(index, largest);
                index = largest;
            }
        }

        public List<NearestDriver> DrainSorted() 
        {
            return _items
                .OrderBy(d => d.Distance)
                .ThenBy(d => d.Id)
                .ToList();
        }

        private void Swap(int i, int j) 
        {
            NearestDriver temp = _items[i];
            _items[i] = _items[j];
            _items[j] = temp;
        }
    }
}
