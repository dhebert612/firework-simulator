using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary
{
    public struct Colour
    {
        public int Red { get; }
        public int Green { get; }
        public int Blue { get; }

        public Colour(int red, int green, int blue)
        {
            if (red < 0 || red > 255) throw new ArgumentException("red value should be between 0 and 255");
            if (green < 0 || green > 255) throw new ArgumentException("green value should be between 0 and 255");
            if (blue < 0 || blue > 255) throw new ArgumentException("blue value should be between 0 and 255");
            Red = red;
            Green = green;
            Blue = blue;
        }

        public static Colour operator +(Colour a, Colour b)
        {
            int red = a.Red + b.Red;
            int green = a.Green + b.Green;
            int blue = a.Blue + b.Blue;
            if (red > 255) red = 255;
            if (green > 255) green = 255;
            if (blue > 255) blue = 255;

            return new Colour(red, green, blue);
        }
        public static Colour operator -(Colour a, Colour b)
        {
            int red = a.Red - b.Red;
            int green = a.Green - b.Green;
            int blue = a.Blue - b.Blue;
            if (red < 0) red = 0;
            if (green < 0) green = 0;
            if (blue < 0) blue = 0;
            return new Colour(red, green, blue);
        }

        public static Colour operator *(Colour a, int multiplier)
        {
            int red = a.Red * multiplier;
            int green = a.Green * multiplier;
            int blue = a.Blue * multiplier;
            if (red > 255) red = 255;
            if (green > 255) green = 255;
            if (blue > 255) blue = 255;
            if (red < 0) red = 0;
            if (green < 0) green = 0;
            if (blue < 0) blue = 0;
            return new Colour(red, green, blue);
        }

        public static bool operator ==(Colour a, Colour b)
        {
            return a.Red == b.Red && a.Green == b.Green && a.Blue == b.Blue;
        }

        public static bool operator !=(Colour a, Colour b)
        {
            return a.Red != b.Red || a.Green != b.Green || a.Blue != b.Blue;
        }
        public override bool Equals(object? obj)
        {
            if (obj is Colour other)
            {
                return Red == other.Red &&
                       Green == other.Green &&
                       Blue == other.Blue;
            }
            return false;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Red, Green, Blue);
        }

        public override string ToString()
        {
            return $"Red: {Red}, Green: {Green}, Blue: {Blue}";
        }
    }
}
