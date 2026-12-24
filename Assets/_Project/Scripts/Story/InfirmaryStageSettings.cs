using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>Tuning values for step 5, the way into the Infirmary. Read-only at runtime.</summary>
    [CreateAssetMenu(menuName = "BunkerMaster/Infirmary Stage Settings", fileName = "InfirmaryStageSettings")]
    public class InfirmaryStageSettings : ScriptableObject
    {
        [Header("Bangs on the staff door (scripted, no actor)")]
        [SerializeField, Min(0f), Tooltip("Seconds the visitors stand at the 3Z door before the bangs")] private float _quietSeconds = 1.5f;
        [SerializeField, Range(0f, 100f), Tooltip("Fear points added by the bangs")] private float _bangFear = 10f;
        [SerializeField, Min(1)] private int _knocks = 6;
        [SerializeField, Min(0.1f), Tooltip("Seconds between knocks")] private float _knockInterval = 0.3f;
        [SerializeField, Min(0f), Tooltip("How far the door jumps with each knock, in metres")] private float _shake = 0.08f;
        [SerializeField, Min(0f), Tooltip("Seconds from the first knock until the visitors run")] private float _reactSeconds = 0.6f;

        [Header("In the Infirmary")]
        [SerializeField, Min(0f), Tooltip("Seconds they stand in the middle, which is how long the GM can order the wheelchair push")] private float _middleSeconds = 8f;
        [SerializeField, Min(0f), Tooltip("Seconds they stay frozen after the wheelchair stops in front of them")] private float _shockSeconds = 2f;
        [SerializeField, Min(1f), Tooltip("If a visitor takes longer than this to arrive, move them there")] private float _walkTimeout = 30f;

        public float QuietSeconds => _quietSeconds;
        public float BangFear => _bangFear;
        public int Knocks => _knocks;
        public float KnockInterval => _knockInterval;
        public float Shake => _shake;
        public float ReactSeconds => _reactSeconds;
        public float MiddleSeconds => _middleSeconds;
        public float ShockSeconds => _shockSeconds;
        public float WalkTimeout => _walkTimeout;
    }
}
