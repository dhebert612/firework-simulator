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
    public class RectangleTests
    {
        [TestMethod()]
        public void Rectangle_Constructor_Test()
        {
            Rectangle rectangle = new Rectangle(0,5,10,20, new Colour(50,50,50));
            float expectedX = 0;
            float expectedY = 5;
            float expectedWidth = 10;
            float expectedHeight = 20;
            Colour expectedColour = new Colour(50,50,50);
            List<Vector> expectedVertices = new List<Vector>(4)
            {
                new Vector(expectedX,expectedY),
                new Vector(expectedX+expectedWidth,expectedY),
                new Vector(expectedX+expectedWidth, expectedY+expectedHeight),
                new Vector(expectedX, expectedY +expectedHeight)
            };
            Assert.AreEqual(expectedX, rectangle.X);
            Assert.AreEqual(expectedY, rectangle.Y);
            Assert.AreEqual(expectedWidth, rectangle.Width);
            Assert.AreEqual(expectedHeight, rectangle.Height);
            Assert.AreEqual(expectedColour, rectangle.Colour);
            CollectionAssert.AreEqual(expectedVertices, rectangle.Vertices);
        }
        [TestMethod]
        public void Vertices_Are_Cached_Lazily()
        {
            var r = new Rectangle(1, 2, 3, 4, new Colour(9, 9, 9));

            var v1 = r.Vertices;
            var v2 = r.Vertices;

            Assert.AreSame(v1, v2);
        }

        [TestMethod]
        public void X_Must_Be_Positive()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Rectangle(-5, 0, 10, 10, new Colour(0, 0, 0)));
        }

        [TestMethod]
        public void Y_Must_Be_Positive()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Rectangle(0, -5, 10, 10, new Colour(0, 0, 0)));
        }

        [TestMethod]
        public void Width_Must_Be_Positive()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Rectangle(0, 0, 0, 10, new Colour(0, 0, 0)));

            Assert.ThrowsException<ArgumentException>(() =>
                new Rectangle(0, 0, -5, 10, new Colour(0, 0, 0)));
        }

        [TestMethod]
        public void Height_Must_Be_Positive()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Rectangle(0, 0, 10, 0, new Colour(0, 0, 0)));

            Assert.ThrowsException<ArgumentException>(() =>
                new Rectangle(0, 0, 10, -5, new Colour(0, 0, 0)));
        }

    }
}