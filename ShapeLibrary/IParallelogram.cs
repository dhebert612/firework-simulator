using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary
{
    public interface IParallelogram : IShape
    {
        List<Vector> Vertices { get; }
        Colour Colour { get; }
        Vector Center { get; }
    }
}
