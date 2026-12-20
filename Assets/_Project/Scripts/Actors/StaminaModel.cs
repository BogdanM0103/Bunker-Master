using System;

namespace BunkerMaster.Actors
{
    /// <summary>One actor's stamina. Recovery in the GM room comes later.</summary>
    public class StaminaModel
    {
        public float Max { get; }
        public float Value { get; private set; }

        public StaminaModel(float max)
        {
            Max = Math.Max(0f, max);
            Value = Max;
        }

        public bool CanSpend(float amount) => Value >= amount;

        /// <summary>Returns false, and spends nothing, if there isn't enough.</summary>
        public bool TrySpend(float amount)
        {
            if (!CanSpend(amount)) return false;
            Value -= amount;
            return true;
        }
    }
}
