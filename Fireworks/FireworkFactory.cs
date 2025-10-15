using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks
{
    public class FireworkFactory
    {
        public static IFirework CreateNewFirework(int width, int height, Colour colour, IExplosionPattern explosionPattern)
        {
            return new Firework(width, height, colour, explosionPattern);
        }
    }
}
