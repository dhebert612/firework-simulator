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
    public class ParallelogramTests
    {
        [TestMethod()]
        public void Parallelogram_Constructor_Test()
        {
            float expectedX = 0f;
            float expectedY = 5f;
            float expectedAngle = 30f;
            float expectedWidth = 10f;
            float expectedHeight = 20f;
            Colour expectedColour = new Colour(50, 50, 50);

            Parallelogram p = new Parallelogram(
                expectedX,
                expectedY,
                expectedAngle,
                expectedWidth,
                expectedHeight,
                expectedColour
            );

            Assert.AreEqual(expectedX, p.X);
            Assert.AreEqual(expectedY, p.Y);
            Assert.AreEqual(expectedWidth, p.Width);
            Assert.AreEqual(expectedHeight, p.Height);
            Assert.AreEqual(expectedColour, p.Colour);

            float angleRad = expectedAngle * (float)(Math.PI / 180.0);
            float expectedSkew = (float)(expectedHeight * Math.Tan(angleRad));
            Assert.AreEqual(expectedSkew, p.Skew);

            Vector expectedCenter = new Vector(
                (expectedX + expectedX + expectedWidth + expectedSkew) / 2f,
                (expectedY + expectedY + expectedHeight) / 2f
            );
            Assert.AreEqual(expectedCenter, p.Center);

            List<Vector> expectedVertices = new List<Vector>(4)
            {
                new Vector(expectedX, expectedY),
                new Vector(expectedX + expectedWidth, expectedY),
                new Vector(expectedX + expectedWidth + expectedSkew, expectedY + expectedHeight),
                new Vector(expectedX + expectedSkew, expectedY + expectedHeight)
            };

            CollectionAssert.AreEqual(expectedVertices, p.Vertices);
        }

        [TestMethod]
        public void Vertices_Are_Cached_Lazily()
        {
            var p = new Parallelogram(1, 2, 15, 3, 4, new Colour(9, 9, 9));

            var v1 = p.Vertices;
            var v2 = p.Vertices;

            Assert.AreSame(v1, v2);
        }

        [TestMethod]
        public void X_Must_Be_Positive()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Parallelogram(-5, 0, 10, 10, 10, new Colour(0, 0, 0)));
        }

        [TestMethod]
        public void Y_Must_Be_Positive()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Parallelogram(0, -5, 10, 10, 10, new Colour(0, 0, 0)));
        }

        [TestMethod]
        public void Width_Must_Be_Positive()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Parallelogram(0, 0, 10, 0, 10, new Colour(0, 0, 0)));

            Assert.ThrowsException<ArgumentException>(() =>
                new Parallelogram(0, 0, 10, -5, 10, new Colour(0, 0, 0)));
        }

        [TestMethod]
        public void Height_Must_Be_Positive()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Parallelogram(0, 0, 10, 10, 0, new Colour(0, 0, 0)));

            Assert.ThrowsException<ArgumentException>(() =>
                new Parallelogram(0, 0, 10, 10, -5, new Colour(0, 0, 0)));
        }
    }
}
