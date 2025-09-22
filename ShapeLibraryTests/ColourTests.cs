using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShapeLibrary;

namespace ShapeLibrary.Tests
{
    [TestClass]
    public class ColourTests
    {
        [TestMethod]
        public void Constructor()
        {
            Colour c = new Colour(10, 20, 30);
            Assert.AreEqual(10, c.Red);
            Assert.AreEqual(20, c.Green);
            Assert.AreEqual(30, c.Blue);
        }

        [TestMethod]
        public void Constructor_InvalidRed_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() => new Colour(-1, 100, 100));
        }

        [TestMethod]
        public void Constructor_InvalidGreen_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() => new Colour(100, -1, 100));
        }

        [TestMethod]
        public void Constructor_InvalidBlue_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() => new Colour(100, 100, -1));
        }

        [TestMethod]
        public void Addition_NormalValues_NoClamping()
        {
            var a = new Colour(50, 60, 70);
            var b = new Colour(10, 20, 30);

            var result = a + b;

            Assert.AreEqual(60, result.Red);
            Assert.AreEqual(80, result.Green);
            Assert.AreEqual(100, result.Blue);
        }

        [TestMethod]
        public void Subtraction_NormalValues_NoFlooring()
        {
            var a = new Colour(100, 90, 80);
            var b = new Colour(10, 20, 30);

            var result = a - b;

            Assert.AreEqual(90, result.Red);
            Assert.AreEqual(70, result.Green);
            Assert.AreEqual(50, result.Blue);
        }

        [TestMethod]
        public void Add_255Max()
        {
            var a = new Colour(200, 250, 250);
            var b = new Colour(100, 10, 20);

            var sum = a + b;

            Assert.AreEqual(255, sum.Red);
            Assert.AreEqual(255, sum.Green);
            Assert.AreEqual(255, sum.Blue);
        }

        [TestMethod]
        public void Subtract_FloorsAt0()
        {
            var a = new Colour(10, 5, 0);
            var b = new Colour(5, 10, 1);

            var diff = a - b;

            Assert.AreEqual(5, diff.Red);
            Assert.AreEqual(0, diff.Green);
            Assert.AreEqual(0, diff.Blue);
        }

        [TestMethod]
        public void Multiply_ByPositive_ClampsAt255()
        {
            var a = new Colour(100, 50, 10);

            a = a * 3;

            Assert.AreEqual(255, a.Red); // 300 -> 255
            Assert.AreEqual(150, a.Green);
            Assert.AreEqual(30, a.Blue);
        }

        [TestMethod]
        public void Multiply_ByNegative_FloorsAt0()
        {
            var a = new Colour(10, 20, 30);

            a = a * -2;

            Assert.AreEqual(0, a.Red);   // -20 -> 0
            Assert.AreEqual(0, a.Green); // -40 -> 0
            Assert.AreEqual(0, a.Blue);  // -60 -> 0
        }

        [TestMethod]
        public void Equality_SameComponents_IsTrue()
        {
            var a = new Colour(1, 2, 3);
            var b = new Colour(1, 2, 3);

            Assert.IsTrue(a == b, "Colours with identical components should be equal.");
            Assert.IsFalse(a != b, "!= should be false for identical colours.");
        }

        [TestMethod]
        public void Equality_DifferentComponents_IsFalse()
        {
            var a = new Colour(5, 10, 15);
            var b = new Colour(5, 99, 15); // Green differs

            Assert.IsFalse(a == b, "Colours with different components should not be equal.");
            Assert.IsTrue(a != b, "!= should be true when any component differs.");
        }

        [TestMethod]
        public void ToString_FormatsAsExpected()
        {
            var c = new Colour(7, 8, 9);
            Assert.AreEqual("Red: 7, Green: 8, Blue: 9", c.ToString());
        }
    }
}
