using System;

namespace BunkerMaster.Rooms
{
    /// <summary>
    /// The maths of an analog clock. A time is in minutes since 12:00,
    /// and an angle is in degrees clockwise from 12.
    /// </summary>
    public static class ClockTime
    {
        private const int MinutesPerTurn = 12 * 60;

        /// <summary>The hour hand also moves between hours.</summary>
        public static float HourAngle(float minutes) => Wrap(minutes, MinutesPerTurn) * 360f / MinutesPerTurn;

        public static float MinuteAngle(float minutes) => Wrap(minutes, 60f) * 6f;

        /// <summary>The time on the way from start to target, always turning forward. t goes from 0 to 1.</summary>
        public static float Lerp(int startMinutes, int targetMinutes, float t) =>
            startMinutes + Wrap(targetMinutes - startMinutes, MinutesPerTurn) * Math.Clamp(t, 0f, 1f);

        private static float Wrap(float value, float length)
        {
            float rest = value % length;
            return rest < 0f ? rest + length : rest;
        }
    }
}
