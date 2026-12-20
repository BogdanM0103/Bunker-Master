namespace BunkerMaster.Core
{
    /// <summary>The active stage's progress bar is full. Step is the Act I step number.</summary>
    public readonly struct StageCompleted : IGameEvent
    {
        public readonly int Step;

        public StageCompleted(int step) => Step = step;
    }
}
