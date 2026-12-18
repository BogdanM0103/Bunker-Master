namespace BunkerMaster.Core
{
    /// <summary>A stage became active. Step is the Act I step number.</summary>
    public readonly struct StageStarted : IGameEvent
    {
        public readonly int Step;

        public StageStarted(int step) => Step = step;
    }
}
