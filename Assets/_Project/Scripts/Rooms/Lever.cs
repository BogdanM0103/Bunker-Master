using UnityEngine;

namespace BunkerMaster.Rooms
{
    /// <summary>A wall lever. Pulling it once is final.</summary>
    public class Lever : MonoBehaviour
    {
        [SerializeField, Tooltip("Where a visitor stands to pull it")] private Transform _pullSpot;
        [SerializeField, Tooltip("The part that turns")] private Transform _handle;
        [SerializeField, Tooltip("The point at the wall it turns around. Its red arrow is the axis")] private Transform _pivot;
        [SerializeField, Tooltip("How far the handle turns when pulled, in degrees")] private float _pulledAngle = 60f;

        public Transform PullSpot => _pullSpot;
        public bool IsPulled { get; private set; }

        public void Pull()
        {
            if (IsPulled) return;
            IsPulled = true;
            _handle.RotateAround(_pivot.position, _pivot.right, _pulledAngle);
        }
    }
}
