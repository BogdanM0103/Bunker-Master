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

        public bool HasPath => _agent.hasPath && !_agent.pathPending;

        /// <summary>Metres left to walk along the path.</summary>
        public float DistanceLeft
        {
            get
            {
                Vector3[] corners = _agent.path.corners;
                float distance = 0f;
                for (int i = 1; i < corners.Length; i++) distance += Vector3.Distance(corners[i - 1], corners[i]);
                return distance;
            }
        }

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

        /// <summary>Opens or closes a named NavMesh area for this character only.</summary>
        public void SetAreaAllowed(string areaName, bool allowed)
        {
            int area = NavMesh.GetAreaFromName(areaName);
            if (area < 0)
            {
                Debug.LogWarning($"There is no NavMesh area called {areaName}. Check Window > AI > Navigation.", this);
                return;
            }

            if (allowed) _agent.areaMask |= 1 << area;
            else _agent.areaMask &= ~(1 << area);
        }

        /// <summary>
        /// A spot in a random direction that can be reached in a straight line.
        /// Stops at walls, props and any area closed to this character.
        /// </summary>
        public Vector3 RandomPointAround(float minDistance, float maxDistance)
        {
            const int tries = 10;
            Vector3 start = transform.position;
            Vector3 point = start;

            for (int i = 0; i < tries; i++)
            {
                Vector3 direction = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward;
                Vector3 target = start + direction * Random.Range(minDistance, maxDistance);
                point = NavMesh.Raycast(start, target, out NavMeshHit hit, _agent.areaMask) ? hit.position : target;
                if (Vector3.Distance(start, point) >= minDistance) break;
            }

            return point;
        }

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
