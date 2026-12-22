using BunkerMaster.Visitors;
using NUnit.Framework;

namespace BunkerMaster.Tests
{
    public class FearModelTests
    {
        [TestCase(0f, 1f)]
        [TestCase(30f, 0.7f)]
        [TestCase(60f, 0.4f)]
        [TestCase(80f, 0.15f)]
        [TestCase(100f, 0.15f)]
        public void SearchEfficiency_MatchesTheGdd(float fear, float expected) =>
            Assert.AreEqual(expected, FearModel.SearchEfficiency(fear));

        [TestCase(0f, 0.4f)]
        [TestCase(30f, 0.28f)]
        [TestCase(60f, 0.16f)]
        [TestCase(80f, 0.06f)]
        public void ClueChance_DropsWithFear(float fear, float expected) =>
            Assert.AreEqual(expected, FearModel.ClueChance(fear, 0.4f), 0.0001f);

        [TestCase(0f, 0f)]
        [TestCase(30f, 0.0706f)]
        [TestCase(60f, 0.1412f)]
        [TestCase(80f, 0.2f)]
        public void FumbleChance_IsZeroWhenCalmAndGrowsWithFear(float fear, float expected) =>
            Assert.AreEqual(expected, FearModel.FumbleChance(fear, 0.2f), 0.001f);

        [TestCase(24.9f, FearState.Calm)]
        [TestCase(25f, FearState.Nervous)]
        [TestCase(50f, FearState.Scared)]
        [TestCase(75f, FearState.Terrified)]
        public void StateFor_ChangesAtTheThresholds(float fear, FearState expected) =>
            Assert.AreEqual(expected, FearModel.StateFor(fear));

        [Test]
        public void Add_NeverPassesTheMaximum()
        {
            var fear = new FearModel();
            fear.Add(250f);
            Assert.AreEqual(FearModel.Max, fear.Value);
        }

        [Test]
        public void Drain_NeverGoesBelowZero()
        {
            var fear = new FearModel();
            fear.Add(5f);
            fear.Drain(10f, 1f);
            Assert.AreEqual(0f, fear.Value);
        }
    }
}
