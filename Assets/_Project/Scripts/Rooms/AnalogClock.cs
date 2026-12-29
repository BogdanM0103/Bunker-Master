using UnityEngine;

namespace BunkerMaster.Rooms
{
    /// <summary>A wall clock whose hands a visitor turns from the start time to the target time.</summary>
    public class AnalogClock : MonoBehaviour
    {
        [SerializeField, Tooltip("Where a visitor stands to set it. The blue arrow is where they face")] private Transform _useSpot;
        [SerializeField, Tooltip("Pivot at the centre of the clock, pointing at 12 when not turned")] private Transform _hourHand;
        [SerializeField, Tooltip("Pivot at the centre of the clock, pointing at 12 when not turned")] private Transform _minuteHand;

        [Header("Time")]
        [SerializeField, Range(1, 12)] private int _startHour = 12;
        [SerializeField, Range(0, 59)] private int _startMinute = 0;
        [SerializeField, Range(1, 12), Tooltip("Placeholder. Also the gate padlock code in step 14")] private int _targetHour = 4;
        [SerializeField, Range(0, 59), Tooltip("Placeholder. Also the gate padlock code in step 14")] private int _targetMinute = 15;

        public Transform UseSpot => _useSpot;
        public string TargetLabel => $"{_targetHour}:{_targetMinute:00}";

        private void Awake() => ShowProgress(0f);

        /// <summary>Shows the hands on the way to the target time: 0 is the start time, 1 the target.</summary>
        public void ShowProgress(float t)
        {
            float minutes = ClockTime.Lerp(_startHour * 60 + _startMinute, _targetHour * 60 + _targetMinute, t);
            Turn(_hourHand, ClockTime.HourAngle(minutes));
            Turn(_minuteHand, ClockTime.MinuteAngle(minutes));
        }

        // The clock's forward axis points into the room, so a positive z turn looks clockwise.
        private static void Turn(Transform hand, float angle)
        {
            if (hand != null) hand.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
