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
            foreach (IFirework firework in Fireworks)
            {
                if (!firework.Exploded || firework.Particles.Count != 0)
                    return false;
            }
            return true;
        }

        public void Update()
        {
            if (Fireworks.Count < 8)
            {
                for (int i = 0; i < Fireworks.Count; i++)
                    Fireworks[i].Update();
            }
            else
            {
                Parallel.For(0, Fireworks.Count, i => Fireworks[i].Update());
            }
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
