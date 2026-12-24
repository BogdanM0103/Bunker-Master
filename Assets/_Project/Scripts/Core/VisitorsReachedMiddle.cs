namespace BunkerMaster.Core
{
    /// <summary>The visitors are in the middle of the room they walked into. Step is the Act I step number.</summary>
    public readonly struct VisitorsReachedMiddle : IGameEvent
    {
        public readonly int Step;

        public VisitorsReachedMiddle(int step) => Step = step;
    }
}
