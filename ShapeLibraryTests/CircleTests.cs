using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary.Tests
{
    [TestClass()]
    public class CircleTests
    {
        [TestMethod]
        public void Circle_Constructor_Test()
        {
            // Arrange
            float x = 10f, y = 20f, radius = 5f;
            var colour = new Colour(1, 2, 3);

            // Act
            var circle = new Circle(x, y, radius, colour);

            // Assert: basic state
            Assert.AreEqual(radius, circle.Radius);
            Assert.AreEqual(colour, circle.Colour);
            Assert.AreEqual(new Vector(x, y), circle.Center);

            // Assert: vertices basic shape
            var vertices = circle.Vertices;
            Assert.AreEqual(50, vertices.Count, "Expected 50 discrete points for the circle polygon.");

            // First vertex should be at angle 0
            Assert.AreEqual(x + radius, vertices[0].X, "First vertex X mismatch.");
            Assert.AreEqual(y, vertices[0].Y, "First vertex Y mismatch.");
        }

        [TestMethod]
        public void Vertices_Are_Cached_Lazily()
        {
            var c = new Circle(0f, 0f, 3f, new Colour(9, 9, 9));

            var v1 = c.Vertices;
            var v2 = c.Vertices;

            // Same reference indicates caching
            Assert.AreSame(v1, v2);
        }

        [TestMethod]
        public void X_Must_Be_Positive()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Circle(-1f, 0f, 5f, new Colour(0, 0, 0)));
        }

        [TestMethod]
        public void Y_Must_Be_Positive()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Circle(0f, -1f, 5f, new Colour(0, 0, 0)));
        }

        [TestMethod]
        public void All_Vertices_Lie_On_Circle()
        {
            var cx = 3f;
            var cy = 4f;
            var r = 10f;
            var c = new Circle(cx, cy, r, new Colour(0, 0, 0));

            foreach (var p in c.Vertices)
            {
                var dx = p.X - cx;
                var dy = p.Y - cy;
                var dist = MathF.Sqrt(dx * dx + dy * dy);
                Assert.AreEqual(r, dist, 1e-3, "A vertex is not at the expected radius.");
            }
        }
    }
}
