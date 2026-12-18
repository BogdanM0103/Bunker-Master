using BunkerMaster.Core;
using UnityEngine;

namespace BunkerMaster.Visitors
{
    /// <summary>
    /// Owns the shared fear meter. For now every ScareEvent counts;
    /// Perception will later decide which scares the visitors notice.
    /// </summary>
    public class VisitorFearMeter : MonoBehaviour
    {
        [SerializeField, Tooltip("Fear lost per second while nothing scares the visitors")] private float _drainPerSecond = 0.3f;
        [SerializeField, Tooltip("Seconds after a scare before fear starts to drain")] private float _drainDelay = 3f;

        private readonly FearModel _fear = new();
        private float _drainStartTime;

        public float Value => _fear.Value;
        public FearState State => _fear.State;

        private void OnEnable() => EventBus.Subscribe<ScareEvent>(OnScare);

        private void OnDisable() => EventBus.Unsubscribe<ScareEvent>(OnScare);

        private void Update()
        {
            if (Time.time >= _drainStartTime) _fear.Drain(_drainPerSecond, Time.deltaTime);
        }

        private void OnScare(ScareEvent scare)
        {
            _fear.Add(scare.Strength);
            _drainStartTime = Time.time + _drainDelay;
            Debug.Log($"[Fear] +{scare.Strength:0}, now {Value:0} ({State})", this);
        }
    }
}
