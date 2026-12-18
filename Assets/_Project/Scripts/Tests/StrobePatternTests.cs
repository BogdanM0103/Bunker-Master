using BunkerMaster.Rooms;
using NUnit.Framework;

namespace BunkerMaster.Tests
{
    public class StrobePatternTests
    {
        [TestCase(0f, 1f)]
        [TestCase(0.3f, 0f)]
        [TestCase(0.6f, 1f)]
        public void Hard_SwitchesBetweenOnAndOff(float time, float expected) =>
            Assert.AreEqual(expected, StrobePattern.Level(time, 2f, false));

        [TestCase(0f, 0f)]
        [TestCase(0.25f, 0.5f)]
        [TestCase(0.5f, 1f)]
        public void Soft_FadesInFromDark(float time, float expected) =>
            Assert.AreEqual(expected, StrobePattern.Level(time, 1f, true), 0.001f);
    }
}
