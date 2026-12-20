using UnityEngine;

namespace BunkerMaster.Core
{
    /// <summary>Tuning values for a whole game. Read-only at runtime.</summary>
    [CreateAssetMenu(menuName = "BunkerMaster/Game Settings", fileName = "GameSettings")]
    public class GameSettings : ScriptableObject
    {
        [SerializeField, Range(60f, 900f), Tooltip("Seconds in one game. GDD: 5-10 minutes")] private float _gameLength = 420f;

        public float GameLength => _gameLength;
    }
}
