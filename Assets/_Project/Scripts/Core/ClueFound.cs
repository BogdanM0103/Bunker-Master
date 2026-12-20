namespace BunkerMaster.Core
{
    /// <summary>The visitors found a clue, such as a paper piece.</summary>
    public readonly struct ClueFound : IGameEvent
    {
        public readonly int Found;
        public readonly int Total;

        public ClueFound(int found, int total)
        {
            Found = found;
            Total = total;
        }
    }
}
