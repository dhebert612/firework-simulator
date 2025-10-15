using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks
{
    internal class ExplosionPattern : IExplosionPattern
    {
        public int NumberOfParticles { get; } 

        public Vector ExplosionVelocity { get; }

        public Vector LaunchVelocity { get; }

        public ExplosionPattern(Vector launchVelocity)
        {
            Random random = new Random();
            int numberOfParicles = random.Next(60,101);
            float vx = (float)(random.NextDouble() * (10 - -10.0)) + -10;
            float vy = (float)(random.NextDouble() * (10 - -10.0)) + -10;
            NumberOfParticles = numberOfParicles;
            ExplosionVelocity = new Vector(vx, vy + launchVelocity.Y);
            LaunchVelocity = launchVelocity;
        }
    }
}
