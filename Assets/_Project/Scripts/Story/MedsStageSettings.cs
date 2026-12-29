using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>Tuning values for step 6, except the search itself (PaperSearchSettings). Times are for calm visitors; fear makes them longer.</summary>
    [CreateAssetMenu(menuName = "BunkerMaster/Meds Stage Settings", fileName = "MedsStageSettings")]
    public class MedsStageSettings : ScriptableObject
    {
        [Header("Seconds of work when calm")]
        [SerializeField, Min(0.1f), Tooltip("Reading the paper together")] private float _readSeconds = 10f;
        [SerializeField, Min(0.1f), Tooltip("Finding the meds")] private float _findMedsSeconds = 6f;
        [SerializeField, Min(0.1f), Tooltip("Placing the meds on the hospital table")] private float _placeMedsSeconds = 3f;

        [Header("Share of the progress bar")]
        [SerializeField, Min(0f), Tooltip("Each paper piece")] private float _pieceShare = 10f;
        [SerializeField, Min(0f)] private float _readShare = 20f;
        [SerializeField, Min(0f)] private float _findMedsShare = 25f;
        [SerializeField, Min(0f)] private float _placeMedsShare = 15f;

        [Header("Alarm")]
        [SerializeField, Min(0f), Tooltip("The alarm sounds by itself after this long if the GM does nothing")] private float _autoAlarmSeconds = 30f;

        [Header("Safety")]
        [SerializeField, Min(1f), Tooltip("If a visitor takes longer than this to arrive, move them there so the game can't get stuck")] private float _walkTimeout = 30f;

        public float ReadSeconds => _readSeconds;
        public float FindMedsSeconds => _findMedsSeconds;
        public float PlaceMedsSeconds => _placeMedsSeconds;
        public float PieceShare => _pieceShare;
        public float ReadShare => _readShare;
        public float FindMedsShare => _findMedsShare;
        public float PlaceMedsShare => _placeMedsShare;
        public float AutoAlarmSeconds => _autoAlarmSeconds;
        public float WalkTimeout => _walkTimeout;
    }
}
