using UnityEngine;
using UnityEngine.AI;

namespace BunkerMaster.Rooms
{
    /// <summary>
    /// A hinged door. Put this on the hinge, with the door panel as a child.
    /// While closed, the NavMeshObstacle cuts the doorway out of the NavMesh, so nobody walks through.
    /// </summary>
    public class LockedDoor : MonoBehaviour
    {
        [SerializeField, Tooltip("Obstacle on the door panel, with Carve enabled")] private NavMeshObstacle _obstacle;
        [SerializeField, Tooltip("How far the door swings, in degrees. Negative swings the other way")] private float _openAngle = 90f;
        [SerializeField, Tooltip("Degrees per second")] private float _swingSpeed = 180f;
        [SerializeField] private bool _startsOpen = true;

        private Quaternion _closedRotation;

        public bool IsOpen { get; private set; }
        public bool IsLocked { get; private set; }
        public bool IsMoving => Quaternion.Angle(transform.localRotation, TargetRotation) > 0.5f;

        private Quaternion TargetRotation =>
            IsOpen ? _closedRotation * Quaternion.Euler(0f, _openAngle, 0f) : _closedRotation;

        private void Awake()
        {
            _closedRotation = transform.localRotation;
            SetOpen(_startsOpen);
            transform.localRotation = TargetRotation;
        }

        private void Update() =>
            transform.localRotation = Quaternion.RotateTowards(
                transform.localRotation, TargetRotation, _swingSpeed * Time.deltaTime);

        /// <summary>Opens the door. Returns false if it is locked.</summary>
        public bool TryOpen()
        {
            if (IsLocked) return false;
            SetOpen(true);
            return true;
        }

        public void Close() => SetOpen(false);

        public void CloseAndLock()
        {
            Close();
            IsLocked = true;
        }

        public void Unlock() => IsLocked = false;

        private void SetOpen(bool open)
        {
            IsOpen = open;
            if (_obstacle != null) _obstacle.enabled = !open;
        }
    }
}
