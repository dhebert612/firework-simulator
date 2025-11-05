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
        private Random _random = new Random();
        public int NumberOfParticles { get; } 
        public int ExplosionLifeSpan { get; }
        
        //Create random impulse for each fragment
        public Vector ExplosionVelocity { 
            get{
                //range [-10, 10]
                float vx = (float)(_random.NextDouble() * (7 + 10) - 10);
                float vy = (float)(_random.NextDouble() * (7 + 10) - 10);
                return new Vector(vx, vy);
            } 
        }

        //Velocity for initial particle
        public Vector LaunchVelocity { get; }

        public ExplosionPattern(Vector launchVelocity)
        {
            NumberOfParticles = _random.Next(60, 101);
            ExplosionLifeSpan = _random.Next(35, 45);
            LaunchVelocity = new Vector(0f, launchVelocity.Y);
        } 
    }
}
