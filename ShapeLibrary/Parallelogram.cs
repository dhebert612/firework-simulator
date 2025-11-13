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
    internal class Parallelogram : IParallelogram
    {
        public float X { get; }
        public float Y { get; }
        public float Width { get; }
        public float Height { get; }
        public float Skew { get; }
        public Colour Colour { get; }
        public Vector Center {  get; }
        public List<Vector> Vertices {
            get
            {
                if (_vertices == null)
                {
                    _vertices = new List<Vector>(4)
                    {
                        new Vector(X, Y),
                        new Vector(X + Width, Y),
                        new Vector(X + Width + Skew, Y + Height),
                        new Vector(X + Skew, Y + Height)
                    };
                }
                return _vertices;
            } 
        }
        private List<Vector>? _vertices;

        public Parallelogram(float x, float y, float angle, float width, float height, Colour colour)
        {
            if (x < 0 || y < 0)
            {
                throw new ArgumentException("X and Y must be above 0");
            }
            if (width <= 0 || height <= 0)
            {
                throw new ArgumentException("Width and Height must be above 0");
            }

            X = x;
            Y = y;
            Width = width;
            Height = height;
            Colour = colour;
            float angleRad = angle * (float)(Math.PI / 180.0);
            Skew = (float)(Height * Math.Tan(angleRad)) / 1;
            Center = new Vector((x + x + Width + Skew)/2,(Y + Y + Height)/2);
        }
    }
}
