using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace DriverCore.Tests
{
    [TestFixture]
    public class DataTests
    {
        private const int MapWidth = 8;
        private const int MapHeight = 8;
        private const int OrderX = 4;
        private const int OrderY = 4;

        //Brute Forse 
        private static IDriverMap CreateBruteMap(IDistanceMetric metric)
        {
            var map = new BruteForceDriverMap(MapWidth, MapHeight, metric);

            map.AddDriver(1, 1, 6);
            map.AddDriver(2, 2, 2);
            map.AddDriver(3, 3, 5);
            map.AddDriver(4, 5, 1);
            map.AddDriver(5, 6, 6);
            map.AddDriver(6, 7, 3);
            map.AddDriver(7, 0, 0);

            return map;
        }

        [Test]
        public void FindNearest_Menhattan_ReturnsTop5()
        {
            IDriverMap map = CreateBruteMap(new ManhattanDistance());

            var result = map.FindNearest(OrderX, OrderY, 5);

            int[] actualIds = result.Select(d => d.Id).ToArray();
            CollectionAssert.AreEqual(new[] { 3, 2, 4, 5, 6 }, actualIds);
        }

        [Test]
        public void FindNearest_Euclidean_ReturnsTop5()
        {
            IDriverMap map = CreateBruteMap(new EuclideanDistance());

            var result = map.FindNearest(OrderX, OrderY, 5);

            int[] actualIds = result.Select(d => d.Id).ToArray();
            CollectionAssert.AreEqual(new[] { 3, 2, 5, 4, 6 }, actualIds);
        }

        [Test]
        public void FindNearest_WhenFewerDriversThanCount_ReturnsALll()
        {
            IDriverMap map = CreateBruteMap(new ManhattanDistance());

            map.Clear();
            map.AddDriver(1, 1, 1);
            map.AddDriver(2, 2, 2);

            var result = map.FindNearest(OrderX, OrderY, 5);

            //int[] actualIds = result.Select(d => d.Id).ToArray();
            Assert.AreEqual(2, result.Count);
        }

        [Test]
        public void FindNearest_WhenMapIsEmpty_ReturnsEmpty() 
        {
            IDriverMap map = CreateBruteMap(new ManhattanDistance());
            map.Clear();

            var result = map.FindNearest(OrderX, OrderY, 5);

            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void AddDriver_WhenCellOccupied_ReturnsFalse() 
        {
            IDriverMap map = CreateBruteMap(new EuclideanDistance());

            map.Clear();
            bool first = map.AddDriver(1, 1, 1);
            bool second = map.AddDriver(2, 1, 1);

            var result = map.FindNearest(OrderX, OrderY, 5);
            Assert.IsTrue(first);
            Assert.IsFalse(second);
            Assert.AreEqual(1, result.Count);
        }

        [Test]
        public void FindNearest_Manhattan_AsymmetricOrder_ReturnsTop5() 
        {
            IDriverMap map = CreateBruteMap(new ManhattanDistance());

            var result = map.FindNearest(1, 6, 5);

            int[] actualIds = result.Select(d => d.Id).ToArray();
            CollectionAssert.AreEqual(new[] { 1, 3, 2, 5, 7 }, actualIds);
        }

        [Test]
        public void MoveDriver_ToOwnCell_ReturnsTrueAndKeepsCoordinates() 
        {
            IDriverMap map = CreateBruteMap(new ManhattanDistance());
            map.Clear();
            map.AddDriver(1, 2, 3);

            bool moved = map.MoveDriver(1, 2, 3);
            Assert.IsTrue(moved);

            var result = map.FindNearest(2, 3, 5);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(0, result[0].Distance);
        }

        [Test]
        public void MoveDriver_ToOccupiedCell_ReturnsFalseAndDoesNotMove() 
        {
            IDriverMap map = CreateBruteMap(new ManhattanDistance());
            map.Clear();
            map.AddDriver(1, 1, 1);
            map.AddDriver(2, 5, 5);

            bool driver1 = map.MoveDriver(1, 5, 5);
            Assert.IsFalse(driver1);

            var result = map.FindNearest(1, 1, 5);
            Assert.AreEqual(2, result.Count);
            Assert.AreEqual(0, result[0].Distance);
        }


        //heap of size k
        private static IDriverMap CreateHeapMap(IDistanceMetric metric) 
        {
            var map = new HeapDriverMap(MapWidth, MapHeight, metric);

            map.AddDriver(1, 1, 6);
            map.AddDriver(2, 2, 2);
            map.AddDriver(3, 3, 5);
            map.AddDriver(4, 5, 1);
            map.AddDriver(5, 6, 6);
            map.AddDriver(6, 7, 3);
            map.AddDriver(7, 0, 0);

            return map;
        }

        [Test]
        public void Heap_MatchesBruteForce_OnSeveralScenarios() 
        {
            var metrics = new IDistanceMetric[] { new ManhattanDistance(), new EuclideanDistance() };
            var points = new (int X, int Y)[] { (4, 4), (1, 6) };
            var counts = new[] { 5, 3 };

            foreach (var metric in metrics) 
            {
                foreach (var point in points) 
                {
                    foreach (var count in counts) 
                    {
                        IDriverMap brute = CreateBruteMap(metric);
                        IDriverMap heap = CreateHeapMap(metric);

                        int[] expected = brute.FindNearest(point.X, point.Y, count).Select(d => d.Id).ToArray();
                        int[] actual = heap.FindNearest(point.X, point.Y, count).Select(d => d.Id).ToArray();

                        CollectionAssert.AreEqual(expected, actual, $"расхождение: метрика {metric.Name}, точка ({point.X};{point.Y}), count={count}");
                    }
                }
            }
        }




        private static IDriverMap CreateRingMap(IDistanceMetric metric)
        {
            var map = new RingDriverMap(MapWidth, MapHeight, metric);

            map.AddDriver(1, 1, 6);
            map.AddDriver(2, 2, 2);
            map.AddDriver(3, 3, 5);
            map.AddDriver(4, 5, 1);
            map.AddDriver(5, 6, 6);
            map.AddDriver(6, 7, 3);
            map.AddDriver(7, 0, 0);

            return map;
        }

        [Test]
        public void Ring_MatchesBruteForce_Manhattan()
        {
            var points = new[] { (X: 4, Y: 4), (X: 1, Y: 6), (X: 0, Y: 0), (X: 7, Y: 7) };
            var counts = new[] { 5, 3, 1 };

            foreach (var point in points)
                foreach (int count in counts)
                {
                    IDriverMap brute = CreateBruteMap(new ManhattanDistance());
                    IDriverMap ring = CreateRingMap(new ManhattanDistance());

                    int[] expected = brute.FindNearest(point.X, point.Y, count).Select(d => d.Id).ToArray();
                    int[] actual = ring.FindNearest(point.X, point.Y, count).Select(d => d.Id).ToArray();

                    CollectionAssert.AreEqual(expected, actual,
                        $"расхождение: точка ({point.X};{point.Y}), count={count}");
                }
        }
    }
}
