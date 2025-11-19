using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary
{
    internal class Oval : IOval
    {
        public float X => throw new NotImplementedException();

        public float Y => throw new NotImplementedException();

        public float Width { get; }

        public float Height {  get; }

        public List<Vector> Vertices
        {
            get
            {
                if(_vertices == null)
                {
                    float q = (float)(2 * Math.PI) / _pointsOnCircle;
                    _vertices = new List<Vector>((int)_pointsOnCircle);
                    float a = Width / 2;
                    float b = Height / 2;
                    for (int i = 0; i < _pointsOnCircle; i++)
                    {
                        float x = (float)(Center.X + a * Math.Cos(q * i));
                        float y = (float)(Center.Y + b * Math.Sin(q * i));
                        Vector point = new Vector(x, y);
                        _vertices.Add(point);
                    }
                    _vertices.Reverse();
                }
                return _vertices;

            }
        }

        public Colour Colour { get; }

        public Vector Center { get; }

        private List<Vector>? _vertices;
        private const float _pointsOnCircle = 50;

        public Oval(float x, float y, float width, float height, Colour colour)
        {
            Center = new Vector(x, y);
            Colour = colour;
            Width = width; 
            Height = height;

        }
    }
}
