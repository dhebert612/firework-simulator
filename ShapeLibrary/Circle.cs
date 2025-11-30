using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
[assembly: InternalsVisibleTo("ShapeLibraryTests")]
namespace ShapeLibrary
{
    internal class Circle : ICircle
    {
        private const float _pointsOnCircle = 12;
        public float Radius { get; }
        public Colour Colour { get; }
        public Vector Center { get; set; }
        private List<Vector>? _vertices;
        /*
         * Construct 'circle' by calculate each point of the 'circle'
         * Circle has 12 points each point is calculated with
         * q = 2pi/12
         * x = x(center) + (r * cos(q*i))
         * y = y(center) + (r * sin(q*i))
         *Lazy instantiate to avoid work unless it is needed 
         */
        public List<Vector> Vertices
        {
            get
            {
                if (_vertices == null)
                {
                    float q = (float)(2 * Math.PI)/_pointsOnCircle;
                    _vertices = new List<Vector>((int)_pointsOnCircle);
                    for (int i =  0; i < _pointsOnCircle; i++)
                    {
                        float x = (float)(Center.X + (Radius * Math.Cos(q * i)));
                        float y = (float)(Center.Y + (Radius * Math.Sin(q * i)));
                        Vector point = new Vector(x, y);
                        _vertices.Add(point);
                    }
                }
                return _vertices;
            }
        }

        public Circle(float x, float y, float radius, Colour colour)
        {
            //if (x < 0 || y < 0)
            //{
            //    throw new ArgumentException("X and Y must be above 0");
            //}
            Center = new Vector(x, y);
            Radius = radius;
            Colour = colour;
        }




    }
}
