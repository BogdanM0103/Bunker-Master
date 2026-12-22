using UnityEngine;

namespace BunkerMaster.Actions
{
    /// <summary>Tuning values for banging on a door. Read-only at runtime.</summary>
    [CreateAssetMenu(menuName = "BunkerMaster/Door Bang Settings", fileName = "DoorBangSettings")]
    public class DoorBangSettings : ScriptableObject
    {
        [SerializeField, Range(0f, 100f), Tooltip("Fear points added by one order")] private float _fear = 10f;
        [SerializeField, Min(0f)] private float _staminaCost = 20f;
        [SerializeField, Min(1), Tooltip("Knocks in one order")] private int _knocks = 4;
        [SerializeField, Min(0.1f), Tooltip("Seconds between knocks")] private float _knockInterval = 0.35f;
        [SerializeField, Min(0f), Tooltip("How far the door jumps with each knock, in metres")] private float _shake = 0.05f;
        [SerializeField, Min(1f), Tooltip("If the actor takes longer than this to reach the door, move him there")] private float _walkTimeout = 30f;

        [Header("Caught at the door")]
        [SerializeField, Range(0f, 100f), Tooltip("Fear points when the visitors open the door and find an actor there")] private float _caughtFear = 5f;
        [SerializeField, Min(0f), Tooltip("How close to the door counts as being caught, in metres")] private float _caughtDistance = 2.5f;

        public float CaughtFear => _caughtFear;
        public float CaughtDistance => _caughtDistance;
        public float Fear => _fear;
        public float StaminaCost => _staminaCost;
        public int Knocks => _knocks;
        public float KnockInterval => _knockInterval;
        public float Shake => _shake;
        public float WalkTimeout => _walkTimeout;
    }
}
