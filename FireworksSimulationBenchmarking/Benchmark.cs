using Fireworks;
using ShapeLibrary;
using System.Diagnostics;

namespace FireworksSimulationBenchmarking
{
    internal class Benchmark
    {
        public static void Main()
        {
            RunBenchmarkWithAverage(100, 100);
            Console.ReadKey();

            RunBenchmarkWithAverage(1000, 100);
            Console.ReadKey();

            RunBenchmarkWithAverage(10000, 100);
            Console.ReadKey();

            RunBenchmarkWithAverage(100000, 100);
            Console.ReadKey();
        }

        private static void RunBenchmarkWithAverage(int count, int runs)
        {
            long totalMs = 0;

            for (int r = 0; r < runs; r++)
            {
                var env = new FireworkEnvironment();
                var watch = Stopwatch.StartNew();

                for (int i = 0; i < count; i++)
                {
                    IExplosionPattern pattern = new ExplosionPattern(new ShapeLibrary.Vector(1, 1));
                    IFirework f = FireworkFactory.CreateNewFirework(800, 600, new Colour(0, 0, 0), pattern);
                    env.AddFireWork(f);
                }

                while (!env.AllDone())
                {
                    env.Update();
                }

                watch.Stop();
                totalMs += watch.ElapsedMilliseconds;
            }

            Console.WriteLine(
                $"{count} fireworks average over {runs} runs: {totalMs / runs} ms");
        }

    }
}
