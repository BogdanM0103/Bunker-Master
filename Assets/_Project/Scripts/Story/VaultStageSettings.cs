using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>Tuning values for step 11. Times are for calm visitors; fear makes them longer.</summary>
    [CreateAssetMenu(menuName = "BunkerMaster/Vault Stage Settings", fileName = "VaultStageSettings")]
    public class VaultStageSettings : ScriptableObject
    {
        [Header("Seconds of work when calm")]
        [SerializeField, Min(0.1f), Tooltip("Opening the vault with the key")] private float _openVaultSeconds = 8f;
        [SerializeField, Min(0.1f), Tooltip("Reading the vault paper together")] private float _readSeconds = 8f;
        [SerializeField, Min(0.1f), Tooltip("Turning the hands of the clock")] private float _setClockSeconds = 8f;

        [Header("Share of the progress bar")]
        [SerializeField, Min(0f)] private float _vaultShare = 35f;
        [SerializeField, Min(0f)] private float _readShare = 30f;
        [SerializeField, Min(0f)] private float _clockShare = 35f;

        [Header("Safety")]
        [SerializeField, Min(1f), Tooltip("If a visitor takes longer than this to arrive, move them there so the game can't get stuck")] private float _walkTimeout = 40f;

        public float OpenVaultSeconds => _openVaultSeconds;
        public float ReadSeconds => _readSeconds;
        public float SetClockSeconds => _setClockSeconds;
        public float VaultShare => _vaultShare;
        public float ReadShare => _readShare;
        public float ClockShare => _clockShare;
        public float WalkTimeout => _walkTimeout;
    }
}
