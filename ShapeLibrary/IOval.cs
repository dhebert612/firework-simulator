using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary
{
    public interface IOval :IShape
    {
        /// <summary>
        /// The x coord of the center of the oval
        /// </summary>
        public float X { get; }
        /// <summary>
        /// The y coord of the center of the oval
        /// </summary>
        public float Y { get; }
        /// <summary>
        /// The width of the oval
        /// </summary>
        public float Width { get; }
        /// <summary>
        /// The height of the oval
        /// </summary>
        public float Height { get; }
    }
}
