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
    public class ParticleFactory
    {
        static public IParticle CreateNewParticle(float x, float y, Colour colour, int lifespan)
        {
            return new Particle(x, y, colour, lifespan);
        }
    }
}
