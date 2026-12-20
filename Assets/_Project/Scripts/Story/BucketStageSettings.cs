using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>Tuning values for the visitors' side of step 3. Times are for calm visitors; fear makes them longer.</summary>
    [CreateAssetMenu(menuName = "BunkerMaster/Bucket Stage Settings", fileName = "BucketStageSettings")]
    public class BucketStageSettings : ScriptableObject
    {
        [SerializeField, Min(0.1f), Tooltip("Seconds to get the key out of the bucket when calm")] private float _takeKeySeconds = 4f;

        [Header("Share of the progress bar")]
        [SerializeField, Min(0f)] private float _takeKeyShare = 50f;
        [SerializeField, Min(0f), Tooltip("Fills as the key gets closer to the door")] private float _bringBackShare = 50f;

        [Header("Safety")]
        [SerializeField, Min(1f), Tooltip("If a visitor takes longer than this to arrive, move them there so the game can't get stuck")] private float _walkTimeout = 30f;

        public float TakeKeySeconds => _takeKeySeconds;
        public float TakeKeyShare => _takeKeyShare;
        public float BringBackShare => _bringBackShare;
        public float WalkTimeout => _walkTimeout;
    }
}
