using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary
{
    public struct Vector
    {
        public float X { get; }
        public float Y { get; }

        public Vector(float x, float y) { X = x; Y = y; }

        public Vector(Vector v)
        {
            X = v.X;
            Y = v.Y;
        }

        public static float Magnitude(Vector v)
        {
            return MathF.Sqrt((MathF.Pow(v.X, 2) + MathF.Pow(v.Y, 2)));
        }

        public static Vector Normalize(Vector v)
        {
            return new Vector(v / Vector.Magnitude(v));
        }
        
        public static Vector operator +(Vector v1, Vector v2)
        {
            return new Vector(v1.X + v2.X, v1.Y + v2.Y);
        }

        public static Vector operator -(Vector v1, Vector v2)
        {
            return new Vector(v1.X - v2.X, v1.Y - v2.Y);
        }

        public static Vector operator *(Vector v1, float multiplier)
        {
            return new Vector(v1.X * multiplier, v1.Y * multiplier);
        }

        public static Vector operator /(Vector v1, float divider)
        {
            return new Vector(v1.X * (1 / divider), v1.Y * (1/divider));
        }

        public override string ToString()
        {
            return $"X: {X}, Y: {Y}";
        }
    }
}
