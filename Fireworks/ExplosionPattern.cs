using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks
{
    public class ExplosionPattern : IExplosionPattern
    {
        public int NumberOfParticles { get; } 

        public Vector ExplosionVelocity { 
            get{
                Random random = new Random();
                float vx = (float)(random.NextDouble() * 20.0 - 10.0);
                float vy = (float)(random.NextDouble() * 20.0 - 10.0);
                return new Vector(vx, vy);
            } 
        }

        public Vector LaunchVelocity { get; }

        public ExplosionPattern(Vector launchVelocity)
        {
            Random random = new Random();
            NumberOfParticles = random.Next(60, 101);

            LaunchVelocity = new Vector(0f, launchVelocity.Y);
        } 
    }
}
