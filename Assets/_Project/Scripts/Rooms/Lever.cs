using UnityEngine;

namespace BunkerMaster.Rooms
{
    /// <summary>A wall lever. Pulling it once is final.</summary>
    public class Lever : MonoBehaviour
    {
        [SerializeField, Tooltip("Where a visitor stands to pull it")] private Transform _pullSpot;
        [SerializeField, Tooltip("The part that turns, with its pivot at the wall")] private Transform _handle;
        [SerializeField, Tooltip("How the handle turns when pulled, in degrees")] private Vector3 _pulledRotation = new(60f, 0f, 0f);

        public Transform PullSpot => _pullSpot;
        public bool IsPulled { get; private set; }

        public void Pull()
        {
            if (IsPulled) return;
            IsPulled = true;
            _handle.localRotation *= Quaternion.Euler(_pulledRotation);
        }
    }
}
