namespace ShapeLibrary
{
    public interface ICannon : IShape
    {
        /// <summary>
        /// The x coord of the lower left corner of the cannon
        /// </summary>
        public float X { get; }
        /// <summary>
        /// The y coord of the lower left corner of the cannon
        /// </summary>
        public float Y { get; }
        /// <summary>
        /// The width of the cannon
        /// </summary>
        public float Width { get; }
        /// <summary>
        /// The height of the cannon
        /// </summary>
        public float Height { get; }

        float Angle { get; set; }
    }
}
