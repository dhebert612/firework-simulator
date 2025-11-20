using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
[assembly: InternalsVisibleTo("ShapeLibraryTests")]
namespace ShapeLibrary
{
    internal class Cannon : ICannon
    {
        private List<Vector>? _vertices;
        private readonly IRectangle _base;
        private readonly IRectangle _barrel;
        private readonly IOval _oval;
        private readonly List<Vector> _baseVertices;
        private readonly List<Vector> _barrelVertices;
        private readonly List<Vector> _ovalVertices;

        private float _angle;
        public float Angle
        {
            get => _angle;
            set
            {
                if (Math.Abs(_angle - value) > float.Epsilon)
                {
                    _angle = value;
                    _vertices = null;
                }
            }
        }

        public float X { get; }
        public float Y { get; }

        public float Width { get; }

        public float Height { get; }

        public List<Vector> Vertices
        {
            get
            {
                if (_vertices == null)
                {
                    _vertices = new List<Vector>();


                    foreach (var v in _baseVertices)
                    {
                        _vertices.Add(Rotate(v));
                    }

                    _vertices.Add(Rotate(_baseVertices[0]));

                    _vertices.Add(Rotate(_barrelVertices[3]));
                    _vertices.Add(Rotate(_barrelVertices[0]));
                    _vertices.Add(Rotate(_barrelVertices[1]));
                    _vertices.Add(Rotate(_barrelVertices[2]));
                    _vertices.Add(Rotate(_barrelVertices[3]));
                    _vertices.Add(Rotate(_barrelVertices[0]));

                    foreach (var v in _ovalVertices)
                    {
                        _vertices.Add(Rotate(v));
                    }

                    _vertices.Add(Rotate(_barrelVertices[0]));
                    _vertices.Add(Rotate(_barrelVertices[3]));
                }

                return _vertices;
            }
        }
        public Colour Colour { get; }
        public Vector Center { get; }

        public Cannon(float x, float y, float width, float height, Colour colour)
        {
            if (width <= 0 || height <= 0)
            {
                throw new ArgumentException("Width and Height must be positive.");
            }
            Colour = colour;
            Width = width;
            Height = height;
            X = x;
            Y = y;
            Angle = 0f;

            _base = ShapesFactory.CreateRectangle(x, y, Width, Height, Colour);

            float barrelWidth = _base.Height * 1.2f;
            float barrelHeight = _base.Width * 1f;
            float xBarrel = _base.X + (_base.Width / 2) - (barrelWidth / 2);
            float yBarrel = _base.Y - barrelHeight;

            _barrel = ShapesFactory.CreateRectangle(xBarrel, yBarrel, barrelWidth, barrelHeight, Colour);

            float ovalX = _barrel.X + (_barrel.Width / 2);
            float ovalY = _barrel.Y;
            float ovalWidth = _barrel.Width;
            float ovalHeight = _barrel.Height * 0.40f;

            _oval = ShapesFactory.CreateOval(ovalX, ovalY, ovalWidth, ovalHeight, Colour);

            _baseVertices = _base.Vertices;
            _barrelVertices = _barrel.Vertices;
            _ovalVertices = _oval.Vertices;

            Center = new Vector(X + Width / 2, Y);
        }
        private Vector Rotate(Vector v)
        {
            float cos = (float)Math.Cos(Angle);
            float sin = (float)Math.Sin(Angle);

            float tx = v.X - Center.X;
            float ty = v.Y - Center.Y;

            float rx = tx * cos - ty * sin;
            float ry = tx * sin + ty * cos;

            return new Vector(Center.X + rx, Center.Y + ry);
        }
    }
}
