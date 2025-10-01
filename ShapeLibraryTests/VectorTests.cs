using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary.Tests
{
    [TestClass()]
    public class VectorTests
    {
        [TestMethod()]
        public void VectorTest()
        {
            Vector vector = new     (3,5);
            float x = 3;
            float y = 5;
            Assert.AreEqual(x, vector.X);
            Assert.AreEqual(y, vector.Y);
        }

        [TestMethod()]
        public void VectorTest1()
        {
            Vector vectorOriginal = new Vector(3,5);
            Vector vectorCopy = new Vector(vectorOriginal);
            float x = 3;
            float y = 5;
            Assert.AreEqual(x, vectorCopy.X);
            Assert.AreEqual(y, vectorCopy.Y);
        }

        [TestMethod()]
        public void MagnitudeTest()
        {
            Vector vector = new Vector(3,4);
            float expected = 5;
            Assert.AreEqual(expected, Vector.Magnitude(vector));
        }

        [TestMethod()]
        public void NormalizeTest()
        {
            Vector vector = new Vector(3,5);
            float expected = 1;
            Assert.AreEqual(expected, Vector.Magnitude(Vector.Normalize(vector)));
        }
        [TestMethod()]
        public void NormalizeTestZeroVector()
        {
            Assert.ThrowsException<ArgumentException>(() =>
            {
                Vector zeroVector = new Vector(0, 0);
                Vector.Normalize(zeroVector);
            });
        }

        [TestMethod()]
        public void AdditionTest()
        {
            Vector v1 = new Vector(3,5);
            Vector v2 = new Vector(10,9);
            Vector expected = new Vector(13,14);
            Assert.AreEqual(expected, v1 +  v2);
        }
        [TestMethod()]
        public void SubtractionTest()
        {
            Vector v1 = new Vector(3, 5);
            Vector v2 = new Vector(10, 9);
            Vector expected = new Vector(-7, -4);
            Assert.AreEqual(expected, v1 - v2);
        }
        [TestMethod()]
        public void MultiplyTest()
        {
            Vector v1 = new Vector(3, 5);
            Vector expected = new Vector(6, 10);
            Assert.AreEqual(expected, v1 * 2);
        }

        [TestMethod()]
        public void DivideTest()
        {
            Vector v1 = new Vector(20, 15);
            Vector expected = new Vector(10, 7.5f);
            Assert.AreEqual(expected, v1 / 2);
        }
    }
}