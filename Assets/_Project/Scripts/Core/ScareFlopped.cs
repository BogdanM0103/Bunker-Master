namespace BunkerMaster.Core
{
    /// <summary>An attack failed to scare the visitors, and they see it. Step is the Act I step number.</summary>
    public readonly struct ScareFlopped : IGameEvent
    {
        public readonly int Step;

        public ScareFlopped(int step) => Step = step;
    }
}
