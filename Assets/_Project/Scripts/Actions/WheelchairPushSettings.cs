using UnityEngine;

namespace BunkerMaster.Actions
{
    /// <summary>Tuning values for the wheelchair push (step 5). Read-only at runtime.</summary>
    [CreateAssetMenu(menuName = "BunkerMaster/Wheelchair Push Settings", fileName = "WheelchairPushSettings")]
    public class WheelchairPushSettings : ScriptableObject
    {
        [SerializeField, Range(0f, 100f), Tooltip("Fear points when the wheelchair stops in front of the visitors")] private float _fear = 20f;
        [SerializeField, Min(0f)] private float _staminaCost = 20f;
        [SerializeField, Min(0.1f), Tooltip("How fast the wheelchair rolls, in metres per second")] private float _rollSpeed = 4f;
        [SerializeField, Min(1f), Tooltip("If the actor takes longer than this to walk somewhere, move him there")] private float _walkTimeout = 30f;

        public float Fear => _fear;
        public float StaminaCost => _staminaCost;
        public float RollSpeed => _rollSpeed;
        public float WalkTimeout => _walkTimeout;
    }
}
