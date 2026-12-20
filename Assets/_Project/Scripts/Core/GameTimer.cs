using System;

namespace BunkerMaster.Core
{
    /// <summary>Counts the game time down to zero.</summary>
    public class GameTimer
    {
        public float Remaining { get; private set; }
        public bool IsOver => Remaining <= 0f;

        public GameTimer(float seconds) => Remaining = Math.Max(0f, seconds);

        public void Tick(float deltaTime) => Remaining = Math.Max(0f, Remaining - deltaTime);
    }
}
