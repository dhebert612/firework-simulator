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
        private readonly Random _rng = new Random();
        private const float JITTER = 0.15f;

        public int NumberOfParticles { get; }
        public Vector ExplosionVelocity
        {
            get
            {
                if (_explosionVectors.Count == 0) return new Vector(0, 0);
                _counter = (_counter + 1) % _explosionVectors.Count;
                var v = _explosionVectors[_counter];
                float scale = 1f + ((float)_rng.NextDouble() * 2f - 1f) * JITTER;
                return v * scale;
            }
        }
        public Vector LaunchVelocity { get; }
        public int ExplosionLifeSpan { get; }
        private IShape _shape;
        private List<Vector> _explosionVectors;
        private int _counter;

        public ShapesExplosion(IShape shape, Vector launchVelocity)
        {
            LaunchVelocity = new Vector(0f, launchVelocity.Y);
            _counter = -1;
            _explosionVectors = new List<Vector>();
            _shape = shape;
            NumberOfParticles = _shape.Vertices.Count;

            for (int i = 0; i < NumberOfParticles; i++)
            {
                _explosionVectors.Add(_shape.Vertices[i] - _shape.Center);
            }
        }
    }
}
