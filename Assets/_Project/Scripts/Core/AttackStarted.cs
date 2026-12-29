namespace BunkerMaster.Core
{
    /// <summary>An actor attacks; the visitors stop working until AttackEnded. Step is the Act I step number.</summary>
    public readonly struct AttackStarted : IGameEvent
    {
        public readonly int Step;

        public AttackStarted(int step) => Step = step;
    }
}
