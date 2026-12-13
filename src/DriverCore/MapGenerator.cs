using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriverCore
{
    public class MapGenerator
    {
        public static List<Driver> Generate(int side, int count, int seed) 
        {
            var random = new Random(seed);
            bool[,] occupied = new bool[side, side];
            var drivers = new List<Driver>();
            int id = 1;

            while (drivers.Count < count) 
            {
                int x = random.Next(side);
                int y = random.Next(side);

                if (occupied[x, y]) continue;

                occupied[x, y] = true;
                drivers.Add(new Driver(id, x, y));
                id++;
            }

            return drivers;
        }
    }
}
