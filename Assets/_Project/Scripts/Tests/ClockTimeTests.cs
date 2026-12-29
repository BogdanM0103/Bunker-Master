using BunkerMaster.Rooms;
using NUnit.Framework;

namespace BunkerMaster.Tests
{
    public class ClockTimeTests
    {
        private const float Tolerance = 0.001f;

        [TestCase(0, 0f, 0f)]        // 12:00
        [TestCase(180, 90f, 0f)]     // 3:00
        [TestCase(390, 195f, 180f)]  // 6:30
        [TestCase(255, 127.5f, 90f)] // 4:15
        public void HandsPointAtTheTime(int minutes, float hourAngle, float minuteAngle)
        {
            Assert.AreEqual(hourAngle, ClockTime.HourAngle(minutes), Tolerance);
            Assert.AreEqual(minuteAngle, ClockTime.MinuteAngle(minutes), Tolerance);
        }

        [Test]
        public void TurnsForward_OverTwelve()
        {
            // From 11:00 to 4:15 is 5 h 15 min forward.
            Assert.AreEqual(817.5f, ClockTime.Lerp(660, 255, 0.5f), Tolerance);
            Assert.AreEqual(ClockTime.HourAngle(255), ClockTime.HourAngle(ClockTime.Lerp(660, 255, 1f)), Tolerance);
            Assert.AreEqual(ClockTime.MinuteAngle(255), ClockTime.MinuteAngle(ClockTime.Lerp(660, 255, 1f)), Tolerance);
        }

        [Test]
        public void ClampsT()
        {
            Assert.AreEqual(660f, ClockTime.Lerp(660, 255, -1f), Tolerance);
            Assert.AreEqual(975f, ClockTime.Lerp(660, 255, 2f), Tolerance);
        }

        [Test]
        public void StaysPut_WhenStartIsTheTarget() =>
            Assert.AreEqual(255f, ClockTime.Lerp(255, 255, 0.5f), Tolerance);
    }
}
