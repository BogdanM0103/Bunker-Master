using UnityEngine;

namespace BunkerMaster.Actions
{
    /// <summary>Tuning values for the axe swing (step 10). Read-only at runtime.</summary>
    [CreateAssetMenu(menuName = "BunkerMaster/Axe Swing Settings", fileName = "AxeSwingSettings")]
    public class AxeSwingSettings : ScriptableObject
    {
        [Header("Chase")]
        [SerializeField, Min(0f), Tooltip("Seconds the visitors get before he runs after them")] private float _headStartSeconds = 0.8f;
        [SerializeField, Range(0f, 100f), Tooltip("Fear points each second while he runs after them")] private float _chaseFearPerSecond = 2f;

        [Header("Axe")]
        [SerializeField, Min(0f), Tooltip("Seconds he takes to pick up the axe")] private float _pickUpSeconds = 1f;
        [SerializeField, Range(0f, 100f), Tooltip("Fear points when he starts to swing")] private float _swingFear = 25f;
        [SerializeField, Min(0.1f), Tooltip("How long he swings: the GM's time to cut the lights")] private float _swingSeconds = 5f;
        [SerializeField, Min(0.1f)] private float _swingsPerSecond = 0.7f;
        [SerializeField, Range(0f, 100f), Tooltip("Extra fear points when the lights return and he is gone")] private float _vanishFear = 10f;

        [Header("Safety")]
        [SerializeField, Min(1f), Tooltip("If the actor takes longer than this to walk somewhere, move him there")] private float _walkTimeout = 40f;

        public float HeadStartSeconds => _headStartSeconds;
        public float ChaseFearPerSecond => _chaseFearPerSecond;
        public float PickUpSeconds => _pickUpSeconds;
        public float SwingFear => _swingFear;
        public float SwingSeconds => _swingSeconds;
        public float SwingsPerSecond => _swingsPerSecond;
        public float VanishFear => _vanishFear;
        public float WalkTimeout => _walkTimeout;
    }
}
