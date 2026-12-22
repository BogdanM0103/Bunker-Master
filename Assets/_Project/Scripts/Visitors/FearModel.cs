using System;

namespace BunkerMaster.Visitors
{
    /// <summary>The one fear value all visitors share, from 0 to 100 (GDD 6.1 and 6.2).</summary>
    public class FearModel
    {
        public const float Max = 100f;

        public float Value { get; private set; }

        public FearState State => StateFor(Value);

        public void Add(float amount) => Value = Math.Clamp(Value + amount, 0f, Max);

        public void Drain(float perSecond, float deltaTime) => Add(-perSecond * deltaTime);

        public static FearState StateFor(float fear)
        {
            if (fear < 25f) return FearState.Calm;
            if (fear < 50f) return FearState.Nervous;
            if (fear < 75f) return FearState.Scared;
            return FearState.Terrified;
        }

        /// <summary>How fast the visitors search and solve: 1 is full speed.</summary>
        public static float SearchEfficiency(float fear)
        {
            switch (StateFor(fear))
            {
                case FearState.Calm: return 1f;
                case FearState.Nervous: return 0.7f;
                case FearState.Scared: return 0.4f;
                default: return 0.15f;
            }
        }

        /// <summary>Chance that a visitor goes straight to a hiding place instead of wandering on.</summary>
        public static float ClueChance(float fear, float calmChance) => calmChance * SearchEfficiency(fear);

        /// <summary>
        /// Chance per second that a visitor fumbles and drops what they are working with,
        /// such as a key: 0 when calm, the given chance when terrified.
        /// </summary>
        public static float FumbleChance(float fear, float terrifiedChance) =>
            terrifiedChance * (1f - SearchEfficiency(fear)) / (1f - SearchEfficiency(Max));
    }
}
