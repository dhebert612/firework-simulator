using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks
{
    public class FireworkEnvironment
    {
        //Controls all the fireworks and keeps track of them
        //Ensure that it caps at 50 total fireworks
        public List<IFirework> Fireworks { get; }

        public FireworkEnvironment()
        {
            Fireworks = new List<IFirework>();
        }

        public void AddFireWork(IFirework firework)
        {
            firework.Launch();
            Fireworks.Add(firework);
            Clear();
        }

        public bool AllDone()
        {
            int count = 0;
            int total = Fireworks.Count;
            foreach(IFirework firework in Fireworks)
            {
                if(firework.Particles.Count == 0 && firework.Exploded)
                {
                    count++;
                }
            }
            if(count == total)
            {
                return true;
            }
            return false;
        }

        public void Update()
        {
            Parallel.ForEach(Fireworks, firework =>
            {
                firework.Update();
            });
        }

        public void Clear()
        {
            if (Fireworks.Count > 100000000)
            {
                Fireworks.Clear();
            }
        }
    }
}
