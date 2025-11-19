using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary
{
    internal class Cannon : ICannon
    {
        private List<Vector>? _vertices;
        private IRectangle _base;
        private IRectangle _barrel;
        private IOval _oval;
        private List<Vector> _baseVertices;
        private List<Vector> _barrelVertices;
        private List<Vector> _ovalVertices;
        public float X {  get; }

        public float Y { get; }

        public float Width {  get; }

        public float Height { get; }

        public List<Vector> Vertices
        {
            get
            {
                if (_vertices == null)
                {
                    _vertices = new List<Vector>(0);
                    _vertices.AddRange(_baseVertices);
                    _vertices.Add(_baseVertices[0]);
                    _vertices.Add(_barrelVertices[3]);
                    _vertices.Add(_barrelVertices[0]);
                    _vertices.Add(_barrelVertices[1]);
                    _vertices.Add(_barrelVertices[2]);
                    _vertices.Add(_barrelVertices[3]);
                    _vertices.Add(_barrelVertices[0]);
                    _vertices.AddRange(_ovalVertices);
                    _vertices.Add(_barrelVertices[0]); 
                    _vertices.Add(_barrelVertices[3]);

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
        }
    }
}
