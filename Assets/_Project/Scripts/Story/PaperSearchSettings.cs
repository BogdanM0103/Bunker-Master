using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>Tuning values for searching a room for paper pieces. Shared by every step with a paper search.</summary>
    [CreateAssetMenu(menuName = "BunkerMaster/Paper Search Settings", fileName = "PaperSearchSettings")]
    public class PaperSearchSettings : ScriptableObject
    {
        [Header("Going to a hiding place")]
        [SerializeField, Range(0.01f, 1f), Tooltip("Chance, at each stop, that a calm visitor goes straight to a hiding place. Fear lowers it")] private float _calmClueChance = 0.4f;
        [SerializeField, Min(0.1f), Tooltip("Seconds a calm visitor needs to search one hiding place. Fear makes it longer")] private float _searchSeconds = 15f;

        [Header("Wandering")]
        [SerializeField, Min(0f), Tooltip("Shortest walk in a random direction, in metres")] private float _minWander = 2f;
        [SerializeField, Min(0f), Tooltip("Longest walk in a random direction, in metres")] private float _maxWander = 5f;
        [SerializeField, Min(0f), Tooltip("Seconds of looking around after each walk")] private float _lookSeconds = 1.5f;

        [Header("Safety")]
        [SerializeField, Min(1f), Tooltip("If a walk takes longer than this, give up on it")] private float _walkTimeout = 20f;

        public float CalmClueChance => _calmClueChance;
        public float SearchSeconds => _searchSeconds;
        public float MinWander => _minWander;
        public float MaxWander => _maxWander;
        public float LookSeconds => _lookSeconds;
        public float WalkTimeout => _walkTimeout;
    }
}
