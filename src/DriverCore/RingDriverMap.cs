using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriverCore
{
    public class RingDriverMap : IDriverMap
    {
        private readonly int[,] _grid;
        private readonly Dictionary<int, Driver> _drivers = new();
        private readonly IDistanceMetric _metric;

        public int WidthN { get; }
        public int HeightM { get; }
        public int DriverCount => _drivers.Count;

        public RingDriverMap(int width, int height, IDistanceMetric metric)
        {
            WidthN = width;
            HeightM = height;
            _metric = metric;
            _grid = new int[width, height];   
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
            if (_grid[x, y] != 0)
            {
                return false;
            }
            _grid[x, y] = id;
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

            if (_grid[x, y] != 0) 
            {
                return false;
            }

            _grid[driver.X, driver.Y] = 0;
            _grid[x, y] = id;
            driver.X = x;
            driver.Y = y;
            return true;
        }

        public bool RemoveDriver(int id) 
        {
            if (!_drivers.TryGetValue(id, out Driver driver)) 
            {
                return false;
            }

            _grid[driver.X, driver.Y] = 0;
            _drivers.Remove(id);
            return true;
        }

        public void Clear() 
        {
            for (int x = 0; x < WidthN; x++) 
            {
                for (int y = 0; y < HeightM; y++) 
                {
                    _grid[x, y] = 0;
                }
            }
            _drivers.Clear();
        }


        public IReadOnlyList<NearestDriver> FindNearest(int x, int y, int count) 
        {
            if (_metric is not ManhattanDistance) 
            {
                throw new System.NotSupportedException("RingDriverMap поддерживает только манхэттенскую метрику.");

            }

            if (count <= 0 || _drivers.Count == 0) 
            {
                return new List<NearestDriver>();
            }

            var collected = new List<NearestDriver>();

            int maxDistance = System.Math.Max(x, WidthN - 1 - x) + System.Math.Max(y, HeightM - 1 - y);

            for (int d = 0; d <= maxDistance; d++) 
            {
                VisitRing(x, y, d, collected);
                if (collected.Count >= count) 
                {
                    break;
                }
            }

            return collected
                .OrderBy(driver => driver.Distance)
                .ThenBy(driver => driver.Id)
                .Take(count)
                .ToList();
        }

        private void VisitRing(int cx, int cy, int d, List<NearestDriver> collected) 
        {
            for (int nx = cx - d; nx <= cx + d; nx++)
            {
                if (nx < 0 || nx >= WidthN) 
                {
                    continue;
                } 

                int offsetY = d - System.Math.Abs(nx - cx);   
                TryAddCell(nx, cy + offsetY, d, collected);

                if (offsetY != 0) 
                {
                    TryAddCell(nx, cy - offsetY, d, collected);
                }
            }
        }

        private void TryAddCell(int x, int y, int distance, List<NearestDriver> collected) 
        {
            if (y < 0 || y >= HeightM) 
            {
                return;
            }

            int id = _grid[x, y];
            if (id == 0) 
            {
                return;
            }

            collected.Add(new NearestDriver { Id = id, X = x, Y = y, Distance = distance });
        }

        private bool IsOutsideMap(int x, int y)
        {
            if ((x < 0 || x >= WidthN) || (y < 0 || y >= HeightM))
            {
                return true;
            }
            return false;
        }
    }
}
