using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriverCore
{
    public class Driver
    {
        public int Id { get; }

        //Координаты 
        public int X { get; set; }
        public int Y { get; set; }

        public Driver(int id, int x, int y) 
        {
            Id = id;
            X = x;
            Y = y;
        }
    }
}
