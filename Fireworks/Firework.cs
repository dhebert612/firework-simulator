using Fireworks;
using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
[assembly: InternalsVisibleTo("FireworksTests")]
namespace Fireworks
{
    internal class Firework : IFirework
    {
        public Colour Colour { get; }
        public IParticle Launcher {  get; }
        public List<IParticle> Particles { get; }
        public bool Exploded
        {
            get
            {
                return Launcher.Done;
            }
        }
        private bool _hasExploded = false;
        private IExplosionPattern _explosionPattern;
        private Random _random = new Random();

        public Firework(int width, int height, Colour colour, IExplosionPattern explosionPattern)
        {
            Particles = new List<IParticle>();
            int x = _random.Next(width + 1);
            int y = height;
            Colour = colour;
            int lifespan = _random.Next(30, 60);
            Launcher = ParticleFactory.CreateNewParticle(x, y, Colour, lifespan);
            _explosionPattern = explosionPattern;
        }
        
        public Firework(int width, int height, int x, int y, Colour colour, int lifespan, IExplosionPattern explosionPattern) 
        {
            Particles = new List<IParticle>();
            Colour = colour;
            Launcher = ParticleFactory.CreateNewParticle(x, y, Colour, lifespan);
            _explosionPattern = explosionPattern;
        }

        //Apply intial impulse for launch
        public void Launch()
        {
            
            Launcher.ApplyVelocity(_explosionPattern.LaunchVelocity);
        }

        /*
         * checks if not exploded to update single launcher particle
         * if exploded then create all the particles from explosion particle
         * add random velocity to each fragment
         * give it a random lifespan
         * finally update all the particles
         */
        public void Update()
        {
            if (!_hasExploded)
            {
                Launcher.Update();

                if (Exploded)
                {
                    _hasExploded = true;
                    var baseVel = Launcher.Velocity;

                    for (int i = 0; i < _explosionPattern.NumberOfParticles; i++)
                    {
                        int fragLifespan = _explosionPattern.ExplosionLifeSpan;
                        int r = _random.Next(0, 256);
                        int g = _random.Next(0, 256);
                        int b = _random.Next(0, 256);
                        Colour colour = new Colour(r,g,b);

                        var frag = ParticleFactory.CreateNewParticle(
                            Launcher.Position.X,
                            Launcher.Position.Y,
                            colour,
                            fragLifespan
                        );
                        
                        frag.ApplyVelocity(baseVel + _explosionPattern.ExplosionVelocity);
                        Particles.Add(frag);
                    }
                }
            }
            for (int i = Particles.Count - 1; i >= 0; i--)
            {
                var p = Particles[i];
                p.Update();
                if (p.Done) Particles.RemoveAt(i);
            }
        }
    }
}
