using UnityEngine;

namespace BunkerMaster.Rooms
{
    /// <summary>The lights of one room: on, off, strobe, or cut for a few seconds by the GM.</summary>
    public class RoomLights : MonoBehaviour
    {
        [SerializeField, Tooltip("The room's normal lights")] private Light[] _lights;
        [SerializeField, Tooltip("The strobe in the middle of the ceiling")] private Light _strobe;
        [SerializeField, Min(0f), Tooltip("Seconds until lights the GM cut come back on by themselves")] private float _cutSeconds = 5f;

        private float _strobeIntensity;
        private float _strobeStartTime;
        private float _flashesPerSecond;
        private bool _softStrobe;
        private bool _isStrobing;
        private bool _isCut;
        private float _cutEndTime;

        public bool IsOn { get; private set; } = true;

        private void Awake()
        {
            if (_strobe == null) return;
            _strobeIntensity = _strobe.intensity;
            _strobe.enabled = false;
        }

        private void Update()
        {
            if (_isCut && Time.time >= _cutEndTime) TurnOn();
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

        /// <summary>The GM turns the lights off; they come back on by themselves. Does nothing if they are already off.</summary>
        public void Cut()
        {
            if (!IsOn) return;
            TurnOff();
            _isCut = true;
            _cutEndTime = Time.time + _cutSeconds;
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
            IsOn = on;
            _isCut = false;
            foreach (Light roomLight in _lights)
                if (roomLight != null) roomLight.enabled = on;
        }
    }
}
