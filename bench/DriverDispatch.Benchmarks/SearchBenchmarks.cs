using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using DriverCore;

namespace DriverDispatch.Benchmarks
{
    [MemoryDiagnoser]
    public class SearchBenchmarks
    {
        [Params(500, 50000)]
        public int DriverCount;

        private const int Seed = 42;
        private const int K = 5;

        private BruteForceDriverMap _brute;
        private HeapDriverMap _heap;
        private RingDriverMap _ring;
        private int _queryX;
        private int _queryY;

        [GlobalSetup]
        public void Setup() 
        {
            int side = (int)System.Math.Sqrt(DriverCount * 20);

            IDistanceMetric metric = new ManhattanDistance();
            List<Driver> drivers = MapGenerator.Generate(side, DriverCount, Seed);

            _brute = new BruteForceDriverMap(side, side, metric);
            _heap = new HeapDriverMap(side, side, metric);
            _ring = new RingDriverMap(side, side, metric);

            foreach (Driver d in drivers)
            {
                _brute.AddDriver(d.Id, d.X, d.Y);
                _heap.AddDriver(d.Id, d.X, d.Y);
                _ring.AddDriver(d.Id, d.X, d.Y);
            }

            _queryX = side / 2;
            _queryY = side / 2;
        }

        [Benchmark(Baseline = true)]
        public IReadOnlyList<NearestDriver> BruteForce()
        {
            return _brute.FindNearest(_queryX, _queryY, K);
        }

        [Benchmark]
        public IReadOnlyList<NearestDriver> Heap()
        {
            return _heap.FindNearest(_queryX, _queryY, K);
        }

        [Benchmark]
        public IReadOnlyList<NearestDriver> Rings()
        {
            return _ring.FindNearest(_queryX, _queryY, K);
        }
    }
}
