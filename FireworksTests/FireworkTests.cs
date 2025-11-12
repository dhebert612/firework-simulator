using Microsoft.VisualStudio.TestTools.UnitTesting;
using Fireworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShapeLibrary;

namespace Fireworks.Tests
{
    internal sealed class TestExplosionPattern : IExplosionPattern
    {
        public Vector LaunchVelocity { get; set; } = new Vector(0f, -3f);
        public Vector ExplosionVelocity { get; set; } = new Vector(1f, 0f);
        public int NumberOfParticles { get; set; } = 12;
        public int ExplosionLifeSpan { get; set; } = 5;
    }
    [TestClass()]
    public class FireworkTests
    {
        [TestMethod]
        public void Ctor_Random_AssignsMembers_AndStartsEmpty()
        {
            var pat = new TestExplosionPattern
            {
                LaunchVelocity = new Vector(0, -300),
                ExplosionVelocity = new Vector(100, 0),
                NumberOfParticles = 10
            };
            var colour = new Colour(10, 20, 30);

            var fw = new Firework(width: 800, height: 600, colour, pat);

            Assert.IsNotNull(fw.Launcher, "Launcher should be created.");
            Assert.IsNotNull(fw.Particles, "Particles list should be initialized.");
            Assert.AreEqual(colour.Red, fw.Colour.Red);
            Assert.AreEqual(colour.Green, fw.Colour.Green);
            Assert.AreEqual(colour.Blue, fw.Colour.Blue);
            Assert.IsFalse(fw.Exploded, "Should not be exploded before any updates.");
            Assert.AreEqual(0, fw.Particles.Count, "No fragments before explosion.");
        }

        [TestMethod]
        public void Launch_Applies_LaunchVelocity_To_Launcher()
        {
            var pat = new TestExplosionPattern { LaunchVelocity = new Vector(12.5f, -34.0f), ExplosionVelocity = new Vector(0, 0), NumberOfParticles = 0 };
            var fw = new Firework(800, 600, new Colour(0, 0, 0), pat);

            fw.Launch();

            Assert.AreEqual(12.5f, fw.Launcher.Velocity.X, 1e-4f);
            Assert.AreEqual(-34.0f, fw.Launcher.Velocity.Y, 1e-4f);
        }

        [TestMethod]
        public void Update_BeforeExplosion_DoesNotSpawnParticles()
        {
            var pat = new TestExplosionPattern { LaunchVelocity = new Vector(0, -10), ExplosionVelocity = new Vector(0, 0), NumberOfParticles = 5 };
            var fw = new Firework(800, 600, x: 200, y: 500, colour: new Colour(0, 0, 0), lifespan: 2, explosionPattern: pat);

            fw = new Firework(800, 600, new Colour(0, 0, 0), pat);
            fw.Launch();

            fw.Update();
            Assert.IsFalse(fw.Exploded);
            Assert.AreEqual(0, fw.Particles.Count);
        }

        [TestMethod]
        public void Update_OnExplosion_Spawns_NumberOfParticles_AndSetsExploded()
        {
            var pat = new TestExplosionPattern { LaunchVelocity = new Vector(0, -10), ExplosionVelocity = new Vector(5, 0), NumberOfParticles = 7 };
            var fw = new Firework(800, 600, x: 300, y: 500, colour: new Colour(0, 0, 0), lifespan: 1, explosionPattern: pat);

            fw = new Firework(800, 600, new Colour(0, 0, 0), pat);
            fw.Launch();

            int safety = 200;
            while (!fw.Exploded && safety-- > 0) fw.Update();

            Assert.IsTrue(fw.Exploded, "firework exploded");
            Assert.AreEqual(pat.NumberOfParticles, fw.Particles.Count, "Must spawn exactly NumberOfParticles fragments.");
        }

        [TestMethod]
        public void Update_Removes_Done_Fragments()
        {
            var pat = new TestExplosionPattern { LaunchVelocity = new Vector(0, -1), ExplosionVelocity = new Vector(0, 0), NumberOfParticles = 0 };
            var fw = new Firework(800, 600, new Colour(0, 0, 0), pat);
            fw.Launch();

            // Manually add a fragment that is already one lifespan from done
            var done = ParticleFactory.CreateNewParticle(0, 0, new Colour(0, 0, 0), 1);
            fw.Particles.Add(done);

            fw.Update();
            Assert.AreEqual(0, fw.Particles.Count, "Update should remove finished particles from the list.");
        }

        [TestMethod]
        public void Launch_WithNullPattern_Throws_WhenAccessingLaunchVelocity()
        {
            var fw = new Firework(800, 600, new Colour(0, 0, 0), explosionPattern: null);

            Assert.ThrowsException<System.NullReferenceException>(() => fw.Launch());
        }
    }
}