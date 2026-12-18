using UnityEngine;

namespace BunkerMaster.Rooms
{
    /// <summary>The lights of one room: on, off, or strobe.</summary>
    public class RoomLights : MonoBehaviour
    {
        [SerializeField, Tooltip("The room's normal lights")] private Light[] _lights;
        [SerializeField, Tooltip("The strobe in the middle of the ceiling")] private Light _strobe;

        private float _strobeIntensity;
        private float _strobeStartTime;
        private float _flashesPerSecond;
        private bool _softStrobe;
        private bool _isStrobing;

        private void Awake()
        {
            if (_strobe == null) return;
            _strobeIntensity = _strobe.intensity;
            _strobe.enabled = false;
        }

        private void Update()
        {
            if (!_isStrobing || _strobe == null) return;

            float level = StrobePattern.Level(Time.time - _strobeStartTime, _flashesPerSecond, _softStrobe);
            _strobe.intensity = _strobeIntensity * level;
        }

        public void TurnOn()
        {
            StopStrobe();
            SetRoomLights(true);
        }

        public void TurnOff()
        {
            StopStrobe();
            SetRoomLights(false);
        }

        /// <summary>Starts the strobe. Soft fades in and out instead of flashing.</summary>
        public void StartStrobe(float flashesPerSecond, bool soft)
        {
            SetRoomLights(false);
            _flashesPerSecond = flashesPerSecond;
            _softStrobe = soft;
            _strobeStartTime = Time.time;
            _isStrobing = true;

            if (_strobe == null) return;
            _strobe.intensity = 0f;
            _strobe.enabled = true;
        }

        private void StopStrobe()
        {
            _isStrobing = false;
            if (_strobe != null) _strobe.enabled = false;
        }

        private void SetRoomLights(bool on)
        {
            foreach (Light roomLight in _lights)
                if (roomLight != null) roomLight.enabled = on;
        }
    }
}
