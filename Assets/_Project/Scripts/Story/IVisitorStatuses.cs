using System.Collections.Generic;
using BunkerMaster.Core;

namespace BunkerMaster.Story
{
    /// <summary>A step that can say what each visitor is doing, for the debug overlay.</summary>
    public interface IVisitorStatuses
    {
        IReadOnlyList<CharacterMotor> Visitors { get; }

        string StatusOf(int visitor);
    }
}
