using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
[assembly: InternalsVisibleTo("FireworksTests")]
namespace Fireworks
{
    internal class Particle : IParticle
    {
        private const float _gravity = 0.2f;
        public Vector Acceleration { get; private set; }
        public Vector Velocity { get; private set; }
        public Vector Position { get; private set; }
        public ICircle Circle { get; private set; }
        public Colour Colour { get; }
        public bool Done { get
            {
                return Lifespan <= 0;
            }
        }
        public int Lifespan { get; private set; }

        public Particle(float x, float y, Colour colour, int lifespan)
        {
            if (lifespan <= 0) throw new ArgumentException("lifespan must be > 0");
            Position = new Vector(x, y);
            Colour = colour;
            Lifespan = lifespan;
            Circle = ShapesFactory.CreateCircle(x, y, 3f, colour);
        }
        
        //Apply constant downward gravity for each frame positive y for down the screen
        public void ApplyGravity()
        {
            Acceleration = new Vector(0, _gravity);
        }

        //Apply velocity to add an initial impulse
        public void ApplyVelocity(Vector velocity)
        {
            Velocity += velocity;
        }

        /*
         * Applies gravity
         * intergrates acceleration to velocity
         * velocity changes the position of the particle
         * decrements lifespan
         * create new circle to render
         */
        public void Update()
        {
            ApplyGravity();
            Velocity += Acceleration;
            Position += Velocity;
            Lifespan -= 1;
            Circle = ShapesFactory.CreateCircle(Position.X, Position.Y, 3f, Colour);
        }

       }
}
