using DrawingLibrary.Graphics;
using ShapeLibrary.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary
{
    public class ShapesFactory
    {
        static public ICircle CreateCircle(float x, float y, float radius, Colour colour)
        {
            return new Circle(x, y, radius, colour);
        }
        static public IRectangle CreateRectangle(float x, float y, float width, float height, Colour colour)
        {
            return CreateRectangle(x, y, width, height, colour);
        }
    }
}
