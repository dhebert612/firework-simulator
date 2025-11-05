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
        public int NumberOfParticles { get; }
        public Vector ExplosionVelocity {
            get
            {
                if(_counter <= 5)
                {
                    _counter++;
                    return _explosionVectors[_counter];
                }
                return new Vector();
            } 
        }
        public Vector LaunchVelocity { get; }
        public int ExplosionLifeSpan { get; }
        private IShape _shape;
        private List<Vector> _explosionVectors;
        private int _counter;

        public ShapesExplosion(IShape shape)
        {
            _counter = 0;
            _explosionVectors = new List<Vector>();
            _shape = shape;
            NumberOfParticles = _shape.Vertices.Count;
            for (int i = 0; i < NumberOfParticles; i++) {
                _explosionVectors.Add(_shape.Vertices[0] - _shape.Vertices[i]);
            }

        }
    }
}

