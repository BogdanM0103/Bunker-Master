using UnityEngine;

namespace BunkerMaster.Actors
{
    /// <summary>A room where the GM can send actors to wait, with one spot per actor.</summary>
    public class ActorPost : MonoBehaviour
    {
        [SerializeField, Tooltip("Shown to the GM")] private string _displayName = "Dark zone";
        [SerializeField, Min(1), Tooltip("The first step in which actors can be sent here")] private int _fromStep = 1;
        [SerializeField, Tooltip("One per actor, in the same order as the actors")] private Transform[] _spots;

        public string DisplayName => _displayName;
        public int FromStep => _fromStep;

        public Transform SpotFor(int actorIndex) => _spots[actorIndex % _spots.Length];
    }
}
