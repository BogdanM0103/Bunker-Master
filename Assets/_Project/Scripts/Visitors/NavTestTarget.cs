using UnityEngine;
using UnityEngine.AI;
namespace BunkerMaster.Visitors
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class NavTestTarget : MonoBehaviour
    {
        [SerializeField]private Transform _target;
        private NavMeshAgent _agent;
        void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
        }
        void Start()
        {
            _agent.SetDestination(_target.position);
        }
    }
}