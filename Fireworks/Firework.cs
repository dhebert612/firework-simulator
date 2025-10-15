using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fireworks;

namespace Fireworks
{
    internal class Firework : IFirework
    {
        public Colour Colour { get; }
        public IExplosionPattern ExplosionPattern { get; set; }
        public IParticle Launcher {  get; }
        public List<IParticle> Particles { get; }
        public bool Exploded
        {
            get
            {
                return Launcher.Done;
            }
        }

        public Firework(int width, int height, Colour colour)
        {
            Random random = new Random();
            int x = random.Next(width + 1);
            int y = height;
            Colour = colour;
            int lifespan = random.Next(60, 121);
            Launcher = ParticleFactory.CreateNewParticle(x, y, Colour, lifespan);
        }
        
        public Firework(int width, int height, Colour colour, int lifespan, IExplosionPattern explosionPattern) 
        {
            Random random = new Random();
            int x = random.Next(width + 1);
            int y = height;
            Launcher = ParticleFactory.CreateNewParticle(x, y, colour, lifespan);
        }

        public void Launch()
        {
            Random random = new Random();
            float vx = (float)(random.NextDouble() * (10 - -10.0)) + -10;
            float vy = (float)(random.NextDouble() * (10 - -10.0)) + -10;
            Vector velocity = new Vector(vx, vy);
            Launcher.ApplyVelocity(velocity);
        }

        public void Update()
        {
            Launcher.Update();
            if (Exploded)
            {
                ExplosionPattern = new ExplosionPattern(Launcher.Velocity);
                for (int i = 0; i < ExplosionPattern.NumberOfParticles; i++)
                {
                    Random random = new Random();
                    int lifespan = random.Next(60, 81);
                    Particles.Add(ParticleFactory.CreateNewParticle(Launcher.Position.X, Launcher.Position.Y, Colour, lifespan));
                }
                foreach(IParticle p in Particles)
                {
                    p.Update();
                    if (p.Done)
                    {
                        Particles.Remove(p);
                    }
                }
            }
        }
    }
}
