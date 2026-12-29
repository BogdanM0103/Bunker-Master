using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>Tuning values for a chase step, such as step 8. Read-only at runtime.</summary>
    [CreateAssetMenu(menuName = "BunkerMaster/Chase Stage Settings", fileName = "ChaseStageSettings")]
    public class ChaseStageSettings : ScriptableObject
    {
        [Header("Jump-out (only used if the stage has a jump-out spot)")]
        [SerializeField, Min(0f), Tooltip("He jumps out by himself if the GM hasn't ordered it by then")] private float _jumpOutAfterSeconds = 30f;
        [SerializeField, Range(0f, 100f), Tooltip("Fear points added when he jumps out")] private float _jumpOutFear = 20f;
        [SerializeField, Min(0f), Tooltip("Seconds from the scare until the visitors run")] private float _reactSeconds = 0.6f;

        [Header("Chase")]
        [SerializeField, Min(0f), Tooltip("How long after the visitors he starts running. Same speed, so he never catches them")] private float _headStartSeconds = 0.8f;
        [SerializeField, Range(0f, 100f), Tooltip("Fear points added every second while a visitor is still running")] private float _chaseFearPerSecond = 2f;
        [SerializeField, Min(1f), Tooltip("If someone takes longer than this to arrive, move them there")] private float _walkTimeout = 30f;

        public float JumpOutAfterSeconds => _jumpOutAfterSeconds;
        public float JumpOutFear => _jumpOutFear;
        public float ReactSeconds => _reactSeconds;
        public float HeadStartSeconds => _headStartSeconds;
        public float ChaseFearPerSecond => _chaseFearPerSecond;
        public float WalkTimeout => _walkTimeout;
    }
}
