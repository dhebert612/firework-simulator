using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks
{
    public class ShapesExplosion : IExplosionPattern
    {
        private readonly Random _random = new Random();

        public int NumberOfParticles { get; }
        public Vector ExplosionVelocity
        {
            get
            {
                _counter++;
                return _explosionVectors[_counter];
            }
        }
        public Vector LaunchVelocity { get; }
        public int ExplosionLifeSpan { get; }
        private IShape _shape;
        private List<Vector> _explosionVectors;
        private int _counter;

        public ShapesExplosion(IShape shape, Vector launchVelocity)
        {
            ExplosionLifeSpan = _random.Next(20, 40);
            LaunchVelocity = new Vector(0f, launchVelocity.Y);
            _counter = -1;
            _explosionVectors = new List<Vector>();
            _shape = shape;
            NumberOfParticles = _shape.Vertices.Count;

            float minSpeed = 3.5f;
            float maxSpeed = 3.75f;
            float jitter = 0.3f;
            foreach (var v in shape.Vertices)
            {
                Vector dir;
                try
                {
                    dir = Vector.Normalize(v - shape.Center);
                }
                catch (Exception ex)
                {
                    continue;
                }

                float mag = minSpeed + (float)_random.NextDouble() * (maxSpeed - minSpeed);

                var j = new Vector(
                    ((float)_random.NextDouble() * 2f - 1f) * jitter,
                    ((float)_random.NextDouble() * 2f - 1f) * jitter
                );

                _explosionVectors.Add(dir * mag + j);
            }
        }
    }
}
