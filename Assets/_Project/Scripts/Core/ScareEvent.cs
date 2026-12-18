using UnityEngine;

namespace BunkerMaster.Core
{
    /// <summary>Something scary happened. Strength is in fear points (0-100).</summary>
    public readonly struct ScareEvent : IGameEvent
    {
        public readonly Vector3 Position;
        public readonly float Strength;

        public ScareEvent(Vector3 position, float strength)
        {
            Position = position;
            Strength = strength;
        }
    }
}
