using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks
{
    internal class FireworkEnvironmenet
    {
        public List<IFirework> Fireworks { get; }

        public void AddFireWork(IFirework firework)
        {
            Fireworks.Add(firework);
        }

        public void Update()
        {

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
