using System;

namespace BunkerMaster.Rooms
{
    /// <summary>Strobe brightness over time, from 0 to 1. Pure math, covered by tests.</summary>
    public static class StrobePattern
    {
        public static float Level(float time, float flashesPerSecond, bool soft)
        {
            float cycle = time * flashesPerSecond;
            float phase = cycle - MathF.Floor(cycle);

            if (soft) return 0.5f - 0.5f * MathF.Cos(phase * 2f * MathF.PI);
            return phase < 0.5f ? 1f : 0f;
        }
    }
}
