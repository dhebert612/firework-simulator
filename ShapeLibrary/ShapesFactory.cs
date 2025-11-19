using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary
{
    /*
     *Determine how shapes are created and return interface so callers don't depend on the concrete class
     *Returns interface to make it easier to change implementation of shape just need to change one line
     *Instead of every call of the concreate class
     */
    public class ShapesFactory
    {
        static public ICircle CreateCircle(float x, float y, float radius, Colour colour)
        {
            return new Circle(x, y, radius, colour);
        }
        static public IRectangle CreateRectangle(float x, float y, float width, float height, Colour colour)
        {
            return new Rectangle(x, y, width, height, colour);
        }
        static public IParallelogram CreateParallelogram(float x, float y, float angle, float width, float height, Colour colour)
        {
            return new Parallelogram(x, y, angle, width, height, colour);
        }
        static public IOval CreateOval(float x, float y, float width, float height, Colour colour)
        {
            return new Oval(x, y, width, height, colour);
        }
        static public ICannon CreateCannon(float x, float y, float width, float height, Colour colour)
        {
            return new Cannon(x, y, width, height, colour);
        }
    }
}
