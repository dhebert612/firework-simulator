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

        [TestMethod]
        public void ApplyVelocity_Is_Additive()
        {
            var p = new Particle(0f, 0f, new Colour(0, 0, 0), lifespan: 5);

            p.ApplyVelocity(new Vector(1f, -2f));
            p.ApplyVelocity(new Vector(-0.5f, 0.5f));

            Assert.AreEqual(0.5f, p.Velocity.X, EPS);
            Assert.AreEqual(-1.5f, p.Velocity.Y, EPS);
        }

        [TestMethod]
        public void ApplyGravity_Sets_Acceleration_To_0_0p2()
        {
            var p = new Particle(0f, 0f, new Colour(0, 0, 0), lifespan: 5);
            p.ApplyGravity();
            Assert.AreEqual(0f, p.Acceleration.X, EPS);
            Assert.AreEqual(0.2f, p.Acceleration.Y, EPS);
        }

        [TestMethod]
        public void Update_OneFrame_Integrates_With_Counter1()
        {
            var p = new Particle(0f, 0f, new Colour(0, 0, 0), lifespan: 3);
            // No initial velocity
            p.Update();

            // After 1st update:
            // v += (0, 0.2*1) => (0, 0.2)
            // x += v          => (0, 0.2)
            Assert.AreEqual(0f, p.Velocity.X, EPS);
            Assert.AreEqual(0.2f, p.Velocity.Y, EPS);
            Assert.AreEqual(0f, p.Position.X, EPS);
            Assert.AreEqual(0.2f, p.Position.Y, EPS);
            Assert.AreEqual(2, p.Lifespan);
            Assert.AreEqual(p.Position, p.Circle.Center, "Circle must follow position each frame.");
        }

        [TestMethod]
        public void Update_TwoFrames_Matches_Expected_Velocity_And_Position_Change()
        {
            var p = new Particle(0f, 0f, new Colour(0, 0, 0), lifespan: 5);

            // Frame 1: v=(0,0)+(0,0.2*1)=(0,0.2), pos=(0,0.2)
            p.Update();
            // Frame 2: v=(0,0.2)+(0,0.2*2)=(0,0.6), pos=(0,0.2)+(0,0.6)=(0,0.8)
            p.Update();

            Assert.AreEqual(0f, p.Velocity.X, EPS);
            Assert.AreEqual(0.6f, p.Velocity.Y, EPS);
            Assert.AreEqual(0f, p.Position.X, EPS);
            Assert.AreEqual(0.8f, p.Position.Y, EPS);
            Assert.AreEqual(3, p.Lifespan);
        }

        [TestMethod]
        public void Circle_Is_Recreated_At_New_Position_Each_Update()
        {
            var p = new Particle(5f, 5f, new Colour(0, 0, 0), lifespan: 2);
            var c0 = p.Circle;

            p.Update();
            var c1 = p.Circle;

            Assert.AreNotSame(c0, c1, "Circle is expected to be rebuilt each frame in current implementation.");
            Assert.AreEqual(p.Position, c1.Center);
        }

        [TestMethod]
        public void Done_Becomes_True_After_Lifespan_Reaches_Zero()
        {
            var p = new Particle(0f, 0f, new Colour(0, 0, 0), lifespan: 2);

            Assert.IsFalse(p.Done);
            p.Update();  // lifespan 1
            Assert.IsFalse(p.Done);
            p.Update();  // lifespan 0
            Assert.IsTrue(p.Done, "Done should be true when lifespan <= 0.");
        }
    }
}