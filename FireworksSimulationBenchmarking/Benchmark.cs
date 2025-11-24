using Fireworks;
using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace FireworksSimulationBenchmarking
{
    internal class Benchmark
    {
        public static void Main()
        {
            FireworkEnvironment env1 = new FireworkEnvironment();
            Stopwatch watch = new Stopwatch();
            bool alldone = false;
            watch.Start();
            for (int i = 0; i < 100; i++)
            { 
                IExplosionPattern pattern = new ExplosionPattern(new ShapeLibrary.Vector(1, 1));
                IFirework f = FireworkFactory.CreateNewFirework(800, 600, new Colour(0,0,0), pattern);
                env1.AddFireWork(f);
            }
            while (!alldone)
            {
                env1.Update();
                if (env1.AllDone())
                {
                    alldone = true;
                    watch.Stop();
                }
            }
           
            Console.WriteLine("100 fireworks take " + watch.ElapsedMilliseconds + "ms");
            Console.ReadKey();
            FireworkEnvironment env = new FireworkEnvironment();
            watch.Restart();
            for (int i = 0; i < 1000; i++)
            {
                IExplosionPattern pattern = new ExplosionPattern(new ShapeLibrary.Vector(1, 1));
                IFirework f = FireworkFactory.CreateNewFirework(800, 600, new Colour(0, 0, 0), pattern);
                env.AddFireWork(f);
            }
            while (!alldone)
            {
                env.Update();
                if (env.AllDone())
                {
                    alldone = true;
                    watch.Stop();
                }
            }

            Console.WriteLine("1000 fireworks take " + watch.ElapsedMilliseconds + "ms");

        }
    }
}
