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
    public class CannonTests
    {
        [TestMethod]
        public void Cannon_Constructor_Sets_Properties_Correctly()
        {
            float x = 100f;
            float y = 580f;
            float width = 30f;
            float height = 15f;
            Colour colour = new Colour(10, 20, 30);

            var cannon = new Cannon(x, y, width, height, colour);

            Assert.AreEqual(x, cannon.X);
            Assert.AreEqual(y, cannon.Y);
            Assert.AreEqual(width, cannon.Width);
            Assert.AreEqual(height, cannon.Height);
            Assert.AreEqual(colour, cannon.Colour);

            float expectedCenterX = x + width / 2f;
            float expectedCenterY = y;
            Assert.AreEqual(expectedCenterX, cannon.Center.X, 0.0001f);
            Assert.AreEqual(expectedCenterY, cannon.Center.Y, 0.0001f);

            Assert.IsNotNull(cannon.Vertices);
            Assert.IsTrue(cannon.Vertices.Count > 0);
        }

        [TestMethod]
        public void Cannon_Vertices_Are_Lazily_Computed_And_Cached()
        {
            var cannon = new Cannon(100f, 580f, 30f, 15f, new Colour(50, 50, 50));

            var v1 = cannon.Vertices;
            var v2 = cannon.Vertices;

            Assert.AreSame(v1, v2);
        }

        [TestMethod]
        public void Cannon_Angle_Change_Invalidates_Vertices_Cache()
        {
            var cannon = new Cannon(100f, 580f, 30f, 15f, new Colour(50, 50, 50));

            var v1 = cannon.Vertices;
            cannon.Angle = (float)(Math.PI / 4);
            var v2 = cannon.Vertices;

            Assert.AreNotSame(v1, v2);
        }

        [TestMethod]
        public void Cannon_Vertices_Rotate_Around_Center_When_Angle_Changes()
        {
            var cannon = new Cannon(100f, 580f, 30f, 15f, new Colour(80, 80, 80));
            var center = cannon.Center;

            var originalVertices = cannon.Vertices;
            var originalFirst = originalVertices[0];

            float dx1 = originalFirst.X - center.X;
            float dy1 = originalFirst.Y - center.Y;
            float distSquared1 = dx1 * dx1 + dy1 * dy1;

            cannon.Angle = (float)(Math.PI / 2);
            var rotatedVertices = cannon.Vertices;
            var rotatedFirst = rotatedVertices[0];

            float dx2 = rotatedFirst.X - center.X;
            float dy2 = rotatedFirst.Y - center.Y;
            float distSquared2 = dx2 * dx2 + dy2 * dy2;

            Assert.IsTrue(
                Math.Abs(rotatedFirst.X - originalFirst.X) > 0.0001f ||
                Math.Abs(rotatedFirst.Y - originalFirst.Y) > 0.0001f,
                "Vertex should move when angle changes."
            );

            Assert.AreEqual(distSquared1, distSquared2, 0.001f, "Rotation should preserve distance from center.");
        }

        [TestMethod]
        public void Cannon_Throws_On_Non_Positive_Dimensions()
        {
            Colour c = new Colour(0, 0, 0);

            Assert.ThrowsException<ArgumentException>(() =>
                new Cannon(0f, 0f, 0f, 10f, c));

            Assert.ThrowsException<ArgumentException>(() =>
                new Cannon(0f, 0f, -5f, 10f, c));

            Assert.ThrowsException<ArgumentException>(() =>
                new Cannon(0f, 0f, 10f, 0f, c));

            Assert.ThrowsException<ArgumentException>(() =>
                new Cannon(0f, 0f, 10f, -5f, c));
        }
    }
}