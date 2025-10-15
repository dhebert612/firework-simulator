using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks
{
    public class ParticleFactory
    {
        static public IParticle CreateNewParticle(float x, float y, Colour colour, int lifespan)
        {
            return new Particle(x, y, colour, lifespan);
        }
    }
}
