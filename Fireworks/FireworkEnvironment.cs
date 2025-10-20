using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks
{
    public class FireworkEnvironment
    {
        public List<IFirework> Fireworks { get; }

        public FireworkEnvironment()
        {
            Fireworks = new List<IFirework>();
        }

        public void AddFireWork(IFirework firework)
        {
            firework.Launch();
            Fireworks.Add(firework);
        }

        public void Update()
        {
            foreach (IFirework firework in Fireworks) { firework.Update(); }
        }

        public void Clear()
        {
            if (Fireworks.Count > 50)
            {
                Fireworks.Clear();
            }
        }
    }
}
