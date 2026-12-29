namespace BunkerMaster.Core
{
    /// <summary>The attacking actor has stopped, so the visitors can work again. Step is the Act I step number.</summary>
    public readonly struct AttackEnded : IGameEvent
    {
        public readonly int Step;

        public AttackEnded(int step) => Step = step;
    }
}
