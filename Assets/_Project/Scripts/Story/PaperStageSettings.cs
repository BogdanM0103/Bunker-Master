using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>Tuning values for step 2, except the search itself (PaperSearchSettings). Times are for calm visitors; fear makes them longer.</summary>
    [CreateAssetMenu(menuName = "BunkerMaster/Paper Stage Settings", fileName = "PaperStageSettings")]
    public class PaperStageSettings : ScriptableObject
    {
        [Header("Seconds of work when calm")]
        [SerializeField, Min(0.1f), Tooltip("Reading the paper together")] private float _readSeconds = 15f;
        [SerializeField, Min(0.1f), Tooltip("Pulling the lever")] private float _leverSeconds = 4f;

        [Header("Share of the progress bar")]
        [SerializeField, Min(0f), Tooltip("Each paper piece")] private float _pieceShare = 15f;
        [SerializeField, Min(0f)] private float _readShare = 20f;
        [SerializeField, Min(0f)] private float _leverShare = 20f;

        [Header("Safety")]
        [SerializeField, Min(1f), Tooltip("If a visitor takes longer than this to arrive, move them there so the game can't get stuck")] private float _walkTimeout = 20f;

        public float ReadSeconds => _readSeconds;
        public float LeverSeconds => _leverSeconds;
        public float PieceShare => _pieceShare;
        public float ReadShare => _readShare;
        public float LeverShare => _leverShare;
        public float WalkTimeout => _walkTimeout;
    }
}
