using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>Tuning values for step 7. Times are for calm visitors; fear makes them longer.</summary>
    [CreateAssetMenu(menuName = "BunkerMaster/Tag Stage Settings", fileName = "TagStageSettings")]
    public class TagStageSettings : ScriptableObject
    {
        [Header("Seconds of work when calm")]
        [SerializeField, Min(0.1f), Tooltip("Finding the plastic tag in the bucket")] private float _findTagSeconds = 8f;
        [SerializeField, Min(0.1f), Tooltip("Finding the paper")] private float _findPaperSeconds = 6f;
        [SerializeField, Min(0.1f), Tooltip("Reading the paper together")] private float _readSeconds = 8f;

        [Header("Share of the progress bar")]
        [SerializeField, Min(0f)] private float _tagShare = 35f;
        [SerializeField, Min(0f)] private float _paperShare = 35f;
        [SerializeField, Min(0f)] private float _readShare = 30f;

        [Header("Light")]
        [SerializeField, Min(0f), Tooltip("How long the visitors stand in the dark before the light shows the way")] private float _darkSeconds = 1.5f;
        [SerializeField, Min(0f), Tooltip("The Infirmary lights come on when a visitor is this close to the end of the passage, in metres")]
        private float _lightAheadDistance = 2.5f;

        [Header("Safety")]
        [SerializeField, Min(1f), Tooltip("If a visitor takes longer than this to arrive, move them there so the game can't get stuck")] private float _walkTimeout = 30f;

        public float FindTagSeconds => _findTagSeconds;
        public float FindPaperSeconds => _findPaperSeconds;
        public float ReadSeconds => _readSeconds;
        public float TagShare => _tagShare;
        public float PaperShare => _paperShare;
        public float ReadShare => _readShare;
        public float DarkSeconds => _darkSeconds;
        public float LightAheadDistance => _lightAheadDistance;
        public float WalkTimeout => _walkTimeout;
    }
}
