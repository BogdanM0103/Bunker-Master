using UnityEngine;
using UnityEngine.AI;

namespace BunkerMaster.Core
{
    /// <summary>Walks or runs a character on the NavMesh. Used by visitors and actors.</summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class CharacterMotor : MonoBehaviour
    {
        [SerializeField, Tooltip("Metres per second when walking")] private float _walkSpeed = 1.6f;
        [SerializeField, Tooltip("Metres per second when running")] private float _runSpeed = 5f;
        [SerializeField, Tooltip("How close counts as arrived, in metres")] private float _arriveDistance = 0.25f;

        private NavMeshAgent _agent;

        /// <summary>True at the end of the path, which can be short of the target if the way is blocked.</summary>
        public bool HasArrived =>
            _agent.isOnNavMesh && !_agent.pathPending
            && _agent.remainingDistance <= _agent.stoppingDistance + _arriveDistance;

        private void Awake() => _agent = GetComponent<NavMeshAgent>();

        public void WalkTo(Vector3 destination) => MoveTo(destination, _walkSpeed);

        public void RunTo(Vector3 destination) => MoveTo(destination, _runSpeed);

        /// <summary>Moves instantly, without walking there.</summary>
        public void Teleport(Vector3 position)
        {
            if (!_agent.Warp(position))
                Debug.LogWarning($"{name}: no NavMesh near {position}, so it could not be moved there.", this);
        }

        public void Face(Quaternion rotation) =>
            transform.rotation = Quaternion.Euler(0f, rotation.eulerAngles.y, 0f);

        private void MoveTo(Vector3 destination, float speed)
        {
            if (!_agent.isOnNavMesh)
            {
                Debug.LogWarning($"{name} is not standing on the NavMesh, so it can't move.", this);
                return;
            }

            _agent.speed = speed;
            _agent.SetDestination(destination);
        }
    }
}
