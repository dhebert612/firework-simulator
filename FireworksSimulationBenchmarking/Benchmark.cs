using Fireworks;
using ShapeLibrary;
using System.Diagnostics;

namespace FireworksSimulationBenchmarking
{
    internal class Benchmark
    {
        public static void Main()
        {
            RunBenchmarkWithAverageShapes(100, 100);
            Console.ReadKey();

            RunBenchmarkWithAverageShapes(1000, 100);
            Console.ReadKey();

            RunBenchmarkWithAverageShapes(5000, 100);
            Console.ReadKey();

            RunBenchmarkWithAverageShapes(10000, 100);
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

        private static void RunBenchmarkWithAverageShapes(int count, int runs)
        {
            long totalMs = 0;

            IShape sharedCircle = ShapesFactory.CreateCircle(0f, 0f, 6f, new Colour(0, 0, 0));

            for (int r = 0; r < runs; r++)
            {
                var env = new FireworkEnvironment();

                for (int i = 0; i < count; i++)
                {
                    var pattern = new ShapesExplosion(sharedCircle, new Vector(0f, -10f));
                    var f = FireworkFactory.CreateNewFirework(800, 600, new Colour(255, 255, 255), pattern);
                    env.AddFireWork(f);
                }

                var watch = Stopwatch.StartNew();
                while (!env.AllDone()) env.Update();
                watch.Stop();

                totalMs += watch.ElapsedMilliseconds;
            }

            Console.WriteLine($"[ShapesExplosion] {count} fireworks avg over {runs} runs: {totalMs / runs} ms");
        }


    }
}
