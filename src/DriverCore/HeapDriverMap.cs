using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriverCore
{
    public class HeapDriverMap : IDriverMap
    {
        private readonly Dictionary<int, Driver> _drivers = new();

        private readonly IDistanceMetric _metric;

        public int WidthN { get; }
        public int HeightM { get; }
        public int DriverCount => _drivers.Count;

        public HeapDriverMap(int width, int height, IDistanceMetric metric)
        {
            WidthN = width;
            HeightM = height;
            _metric = metric;
        }

        public bool AddDriver(int id, int x, int y)
        {
            if (IsOutsideMap(x, y))
            {
                return false;
            }
            if (_drivers.ContainsKey(id))
            {
                return false;
            }
            if (IsCellOccupied(x, y))
            {
                return false;
            }

            _drivers.Add(id, new Driver(id, x, y));
            return true;
        }

        public bool MoveDriver(int id, int x, int y)
        {
            if (!_drivers.TryGetValue(id, out Driver driver))
            {
                return false;
            }
            if (driver.X == x && driver.Y == y)
            {
                return true;
            }
            if (IsOutsideMap(x, y))
            {
                return false;
            }
            if (IsCellOccupied(x, y))
            {
                return false;
            }

            driver.X = x;
            driver.Y = y;
            return true;
        }

        public bool RemoveDriver(int id) => _drivers.Remove(id);
        public void Clear() => _drivers.Clear();


        public IReadOnlyList<NearestDriver> FindNearest(int x, int y, int count) 
        {
            if (count <= 0 || _drivers.Count == 0) 
            {
                return new List<NearestDriver>();
            }

            var heap = new DriverMaxHeap(count);

            foreach (Driver driver in _drivers.Values) 
            {
                long distance = _metric.DistanceForCompare(driver.X, driver.Y, x, y);
                //var candidate = new NearestDriver { Id = driver.Id, X = driver.X, Y = driver.Y, Distance = distance };

                if (heap.Count < count)
                {
                    heap.Push(new NearestDriver
                    {
                        Id = driver.Id,
                        X = driver.X,
                        Y = driver.Y,
                        Distance = distance
                    });
                }
                else if (DriverMaxHeap.KeyLess(distance, driver.Id, heap.PeekMax())) 
                {
                    heap.PopMax();
                    heap.Push(new NearestDriver
                    {
                        Id = driver.Id,
                        X = driver.X,
                        Y = driver.Y,
                        Distance = distance
                    });
                }
            }

            return heap.DrainSorted();
        }

        //Проверки
        private bool IsOutsideMap(int x, int y)
        {
            if ((x < 0 || x >= WidthN) || (y < 0 || y >= HeightM))
            {
                return true;
            }
            return false;
        }

        private bool IsCellOccupied(int x, int y)
        {
            foreach (Driver driver in _drivers.Values)
            {
                if (driver.X == x && driver.Y == y)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
