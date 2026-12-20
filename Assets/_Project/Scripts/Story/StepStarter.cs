using System.Collections;
using BunkerMaster.Core;
using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>For sandbox scenes only: starts one step directly, with the fear the step before it leaves behind.</summary>
    public class StepStarter : MonoBehaviour
    {
        [SerializeField, Min(1)] private int _step = 2;
        [SerializeField, Range(0f, 100f), Tooltip("Fear points left over from the step before")] private float _startFear = 30f;
        [SerializeField, Min(0f), Tooltip("Seconds spent in the step before, for orders the GM gives early. 0 = start at once")] private float _previousStepSeconds;

        private float _startTime;

        public int Step => _step;

        /// <summary>Seconds until the step starts, 0 once it has.</summary>
        public float SecondsLeft => Mathf.Max(0f, _startTime - Time.time);

        private IEnumerator Start()
        {
            if (_startFear > 0f) EventBus.Publish(new ScareEvent(transform.position, _startFear));
            if (_previousStepSeconds > 0f)
            {
                _startTime = Time.time + _previousStepSeconds;
                EventBus.Publish(new StageStarted(_step - 1));
                yield return new WaitForSeconds(_previousStepSeconds);
            }

            EventBus.Publish(new StageStarted(_step));
        }
    }
}
