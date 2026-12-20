using UnityEngine;

namespace BunkerMaster.Actions
{
    /// <summary>Tuning values for the bucket handoff. Read-only at runtime.</summary>
    [CreateAssetMenu(menuName = "BunkerMaster/Bucket Handoff Settings", fileName = "BucketHandoffSettings")]
    public class BucketHandoffSettings : ScriptableObject
    {
        [SerializeField, Range(0f, 100f), Tooltip("Fear points if the actor was at the bucket before the visitors arrived")] private float _fearOnTime = 20f;
        [SerializeField, Range(0f, 100f), Tooltip("Fear points if he came too late")] private float _fearLate = 5f;
        [SerializeField, Min(0f), Tooltip("Seconds until the bucket comes down by itself, with no scare")] private float _fallbackSeconds = 30f;
        [SerializeField, Min(1f), Tooltip("If the actor takes longer than this on one walk, move him there. The real way is long")] private float _walkTimeout = 120f;

        public float FallbackSeconds => _fallbackSeconds;
        public float WalkTimeout => _walkTimeout;

        public float FearFor(bool isLate) => isLate ? _fearLate : _fearOnTime;
    }
}
