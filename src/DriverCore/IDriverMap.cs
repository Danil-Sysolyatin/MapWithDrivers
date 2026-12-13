using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriverCore
{
    public interface IDriverMap
    {
        // Размер карты: N и M
        int WidthN {  get; }
        int HeightM { get; }
        int DriverCount { get; }

        bool AddDriver(int id, int x, int y);
        bool MoveDriver(int id, int x, int y);
        bool RemoveDriver(int id);
        void Clear();

        IReadOnlyList<NearestDriver> FindNearest(int x, int y, int k);
    }
}
