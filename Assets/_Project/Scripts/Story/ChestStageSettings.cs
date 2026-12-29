using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>Tuning values for step 10. Times are for calm visitors; fear makes them longer.</summary>
    [CreateAssetMenu(menuName = "BunkerMaster/Chest Stage Settings", fileName = "ChestStageSettings")]
    public class ChestStageSettings : ScriptableObject
    {
        [Header("Seconds of work when calm")]
        [SerializeField, Min(0.1f), Tooltip("Working out the code of the chest lock")] private float _codeSeconds = 12f;
        [SerializeField, Min(0.1f), Tooltip("Opening the lock")] private float _lockSeconds = 12f;

        [Header("Share of the progress bar")]
        [SerializeField, Min(0f)] private float _codeShare = 50f;
        [SerializeField, Min(0f)] private float _lockShare = 50f;

        [Header("Safety")]
        [SerializeField, Min(1f), Tooltip("If a visitor takes longer than this to arrive, move them there so the game can't get stuck")] private float _walkTimeout = 30f;

        public float CodeSeconds => _codeSeconds;
        public float LockSeconds => _lockSeconds;
        public float CodeShare => _codeShare;
        public float LockShare => _lockShare;
        public float WalkTimeout => _walkTimeout;
    }
}
