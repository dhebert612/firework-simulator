using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
[assembly: InternalsVisibleTo("ShapeLibraryTests")]
namespace ShapeLibrary
{
    public class Rectangle : IRectangle
    {
        public float X { get; }
        public float Y { get; }
        public float Width { get; }
        public float Height { get; }
        public Colour Colour { get; }
        public Vector Center { get; }
        private List<Vector>? _vertices;
        /*
         * Calculate vertices of the triangle
         * contstruct from Upper-left, Upper-right, Lower-right, and Lower-Left
         * Lazy instantiate to avoid work unless it is needed
         */
        public List<Vector> Vertices
        {
            get
            {
                if (_vertices == null)
                {
                    _vertices = new List<Vector>(4)
                    {
                        new Vector(X, Y),
                        new Vector(X + Width, Y),
                        new Vector(X + Width, Y + Height),
                        new Vector(X, Y + Height)
                    };
                }
                return _vertices;
            }
        }
        internal Rectangle(float x, float y, float width, float height, Colour colour)
        {
            if(x < 0 || y < 0)
            {
                throw new ArgumentException("X and Y must be above 0");
            }
            if(width <= 0 || height <= 0)
            {
                throw new ArgumentException("Width and Height must be above 0");
            }
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Colour = colour;
            Center = new Vector(X + Width * 0.5f, Y + Height * 0.5f);
        }
    }
}
