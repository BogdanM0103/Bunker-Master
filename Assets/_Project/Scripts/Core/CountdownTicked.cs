namespace BunkerMaster.Core
{
    /// <summary>The round-start speaker announced a number. 0 means "go".</summary>
    public readonly struct CountdownTicked : IGameEvent
    {
        public readonly int Number;

        public CountdownTicked(int number) => Number = number;
    }
}
