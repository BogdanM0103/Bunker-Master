using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>Tuning values for the step 1 opening sequence. Read-only at runtime.</summary>
    [CreateAssetMenu(menuName = "BunkerMaster/Opening Settings", fileName = "OpeningSettings")]
    public class OpeningSettings : ScriptableObject
    {
        [Header("Entry")]
        [SerializeField, Min(0f), Tooltip("Seconds between one visitor setting off and the next")] private float _visitorSpacing = 0.8f;

        [Header("Line-up")]
        [SerializeField, Min(0f), Tooltip("Seconds the actor stands in view before the lights go off")] private float _lineUpHold = 1.5f;

        [Header("Countdown")]
        [SerializeField, Min(1)] private int _countdownFrom = 5;
        [SerializeField, Min(0.1f), Tooltip("Seconds between numbers")] private float _countdownInterval = 1f;

        [Header("Strobe and scare")]
        [SerializeField, Min(0.5f), Tooltip("GDD: 3-4 seconds")] private float _strobeDuration = 3.5f;
        [SerializeField, Min(0.1f)] private float _flashesPerSecond = 8f;
        [SerializeField, Range(0f, 100f), Tooltip("Fear points added by the scare")] private float _scareStrength = 30f;

        [Header("Photosensitivity")]
        [SerializeField, Tooltip("Replaces the strobe with slow, soft fades")] private bool _reduceFlashing;
        [SerializeField, Range(0.1f, 2f)] private float _softFadesPerSecond = 1f;

        [Header("Exit")]
        [SerializeField, Min(0f), Tooltip("Seconds the actor needs from the closet to the GM room through the hidden passage")] private float _passageDuration = 12f;

        [Header("Safety")]
        [SerializeField, Min(1f), Tooltip("If a character takes longer than this to arrive, move them there so the game can't get stuck")] private float _walkTimeout = 20f;

        public float VisitorSpacing => _visitorSpacing;
        public float LineUpHold => _lineUpHold;
        public int CountdownFrom => _countdownFrom;
        public float CountdownInterval => _countdownInterval;
        public float StrobeDuration => _strobeDuration;
        public bool SoftStrobe => _reduceFlashing;
        public float StrobeRate => _reduceFlashing ? _softFadesPerSecond : _flashesPerSecond;
        public float ScareStrength => _scareStrength;
        public float PassageDuration => _passageDuration;
        public float WalkTimeout => _walkTimeout;
    }
}
