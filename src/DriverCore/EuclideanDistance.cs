using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriverCore
{
    public class EuclideanDistance : IDistanceMetric
    {
        public string Name => "Euclidean (L2)";

        public long DistanceForCompare(int x1, int y1, int x2, int y2) 
        {
            long dx = (long)x1 - x2;
            long dy = (long)y1 - y2;

            long resultSquared = dx * dx + dy * dy;
            return resultSquared;
        }
    }
}
