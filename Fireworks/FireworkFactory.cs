using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks
{
    /*
     *Determine how particles are created and return interface so callers don't depend on the concrete class
     *Returns interface to make it easier to change implementation of particle just need to change one line
     *Instead of every call of the concreate class
     */
    public class FireworkFactory
    {
        public static IFirework CreateNewFirework(int width, int height, Colour colour, IExplosionPattern explosionPattern)
        {
            return new Firework(width, height, colour, explosionPattern);
        }

        public static IFirework CreateNewFirework(int width, int height, int x, int y, Colour colour, int lifespan, IExplosionPattern pattern)
        {
            return new Firework(width, height, x, y, colour, lifespan, pattern);
        }
    }
}
