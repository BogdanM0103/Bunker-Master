using UnityEngine;

namespace BunkerMaster.Actions
{
    /// <summary>Tuning values for the ambush (step 9). Read-only at runtime.</summary>
    [CreateAssetMenu(menuName = "BunkerMaster/Ambush Settings", fileName = "AmbushSettings")]
    public class AmbushSettings : ScriptableObject
    {
        [SerializeField, Range(0f, 100f), Tooltip("Fear points when he jumps out in front of the visitors")] private float _fear = 15f;
        [SerializeField, Min(0f)] private float _staminaCost = 20f;
        [SerializeField, Min(0f), Tooltip("Seconds he stays in front of the visitors before he goes back")] private float _staySeconds = 1.5f;
        [SerializeField, Min(1f), Tooltip("If the actor takes longer than this to walk somewhere, move him there")] private float _walkTimeout = 15f;

        public float Fear => _fear;
        public float StaminaCost => _staminaCost;
        public float StaySeconds => _staySeconds;
        public float WalkTimeout => _walkTimeout;
    }
}
