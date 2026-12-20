using BunkerMaster.Core;
using NUnit.Framework;

namespace BunkerMaster.Tests
{
    public class GameTimerTests
    {
        [Test]
        public void Tick_CountsDownAndStopsAtZero()
        {
            var timer = new GameTimer(10f);
            timer.Tick(4f);
            Assert.AreEqual(6f, timer.Remaining);
            Assert.IsFalse(timer.IsOver);
            timer.Tick(60f);
            Assert.AreEqual(0f, timer.Remaining);
            Assert.IsTrue(timer.IsOver);
        }
    }
}
