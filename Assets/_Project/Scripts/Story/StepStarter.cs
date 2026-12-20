using BunkerMaster.Core;
using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>For sandbox scenes only: starts one step directly, with the fear the step before it leaves behind.</summary>
    public class StepStarter : MonoBehaviour
    {
        [SerializeField, Min(1)] private int _step = 2;
        [SerializeField, Range(0f, 100f), Tooltip("Fear points left over from the step before")] private float _startFear = 30f;

        private void Start()
        {
            if (_startFear > 0f) EventBus.Publish(new ScareEvent(transform.position, _startFear));
            EventBus.Publish(new StageStarted(_step));
        }
    }
}
