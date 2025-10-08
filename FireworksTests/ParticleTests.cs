using Fireworks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks.Tests
{
    [TestClass()]
    public class ParticleTests
    {
        private const float EPS = 1e-4f;
        [TestMethod]
        public void Ctor_Sets_State_And_Builds_Circle()
        {
            var p = new Particle(10f, 20f, new Colour(1, 2, 3), lifespan: 5);

            Assert.AreEqual(5, p.Lifespan);
            Assert.AreEqual(10f, p.Position.X, EPS);
            Assert.AreEqual(20f, p.Position.Y, EPS);
            Assert.IsFalse(p.Done, "Should not be done at start.");
            Assert.IsNotNull(p.Circle, "Circle drawable must be created.");
            Assert.AreEqual(p.Position, p.Circle.Center, "Circle center must match particle position.");
        }

        [TestMethod]
        public void Ctor_Throws_On_NonPositive_Lifespan()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Particle(0f, 0f, new Colour(0, 0, 0), lifespan: 0));

            Assert.ThrowsException<ArgumentException>(() =>
                new Particle(0f, 0f, new Colour(0, 0, 0), lifespan: -3));
        }

        [TestMethod()]
        public void ApplyVelocityTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void UpdateTest()
        {
            Assert.Fail();
        }
    }
}