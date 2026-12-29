using System.Collections;
using UnityEngine;

namespace BunkerMaster.Rooms
{
    /// <summary>The alarm with its blinking red light. It can only sound once, after it has been armed.</summary>
    public class AlarmSiren : MonoBehaviour
    {
        [SerializeField, Tooltip("The red light. Off until the alarm sounds")] private Light _light;
        [SerializeField, Range(0.1f, 2f), Tooltip("Kept low so it isn't a strobe")] private float _blinksPerSecond = 1f;
        [SerializeField, Min(0f), Tooltip("How long the light blinks")] private float _soundSeconds = 8f;

        public bool IsArmed { get; private set; }
        public bool HasSounded { get; private set; }
        public bool CanSound => IsArmed && !HasSounded;

        private void Awake()
        {
            if (_light != null) _light.enabled = false;
        }

        /// <summary>From now on the alarm can be sounded.</summary>
        public void Arm() => IsArmed = true;

        /// <summary>Returns false if the alarm can't sound now.</summary>
        public bool Sound()
        {
            if (!CanSound) return false;
            HasSounded = true;
            Debug.Log("[Alarm] The alarm sounds", this);
            StartCoroutine(Blink());
            return true;
        }

        private IEnumerator Blink()
        {
            if (_light == null) yield break;

            float halfPeriod = 0.5f / _blinksPerSecond;
            float endTime = Time.time + _soundSeconds;
            while (Time.time < endTime)
            {
                _light.enabled = true;
                yield return new WaitForSeconds(halfPeriod);
                _light.enabled = false;
                yield return new WaitForSeconds(halfPeriod);
            }
        }
    }
}
