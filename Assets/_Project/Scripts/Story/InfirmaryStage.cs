using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BunkerMaster.Core;
using BunkerMaster.Rooms;
using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>
    /// Step 5, the visitors' side: scripted bangs on the staff door scare them, they run through 3Z to the middle
    /// of the Infirmary and stop there for a moment. That moment is when the wheelchair can be pushed at them.
    /// Starts on StageStarted(5) and ends by publishing StageStarted(6). The actor's side is WheelchairPush.
    /// </summary>
    public class InfirmaryStage : MonoBehaviour, IVisitorStatuses
    {
        private const int Step = 5;

        [SerializeField] private InfirmaryStageSettings _settings;
        [SerializeField, Tooltip("Writes every action to the Console")] private bool _logActions = true;
        [SerializeField] private CharacterMotor[] _visitors;
        [SerializeField, Tooltip("Shut when the step starts. Leave empty if the staff door is always shut in this scene")] private LockedDoor _staffDoor;
        [SerializeField, Tooltip("The panel of the staff door to Welcome area, which shakes")] private Transform _staffDoorPanel;
        [SerializeField] private Wheelchair _wheelchair;
        [SerializeField, Tooltip("In the middle of the Infirmary, one per visitor. The blue arrow is where they face")] private Transform[] _middleSpots;

        private string[] _statuses = Array.Empty<string>();
        private float _middleEndTime;

        public InfirmaryStageBeat Beat { get; private set; } = InfirmaryStageBeat.NotStarted;
        public IReadOnlyList<CharacterMotor> Visitors => _visitors;

        /// <summary>Seconds left to order the wheelchair push, 0 outside that moment.</summary>
        public float MiddleSecondsLeft => Beat == InfirmaryStageBeat.InTheMiddle ? Mathf.Max(0f, _middleEndTime - Time.time) : 0f;

        public string StatusOf(int visitor) => visitor < _statuses.Length ? _statuses[visitor] : "";

        private void OnEnable() => EventBus.Subscribe<StageStarted>(OnStageStarted);

        private void OnDisable() => EventBus.Unsubscribe<StageStarted>(OnStageStarted);

        private void OnStageStarted(StageStarted stage)
        {
            if (stage.Step != Step || Beat != InfirmaryStageBeat.NotStarted || !IsSetUp()) return;
            StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            _statuses = new string[_visitors.Length];

            Beat = InfirmaryStageBeat.AtThe3ZDoor;
            SetAllStatuses("Wait");
            if (_staffDoor != null) _staffDoor.Close();
            yield return new WaitForSeconds(_settings.QuietSeconds);
            Log("Bangs on the staff door (scripted)");
            EventBus.Publish(new ScareEvent(_staffDoorPanel.position, _settings.BangFear));
            StartCoroutine(Bang());
            SetAllStatuses("Startled");
            yield return new WaitForSeconds(_settings.ReactSeconds);

            Beat = InfirmaryStageBeat.Running;
            Log("The visitors run through 3Z");
            Coroutine[] runs = _visitors.Select((visitor, i) => StartCoroutine(RunToMiddle(i))).ToArray();
            foreach (Coroutine run in runs) yield return run;

            Beat = InfirmaryStageBeat.InTheMiddle;
            _middleEndTime = Time.time + _settings.MiddleSeconds;
            Log("The visitors are in the middle of the Infirmary");
            EventBus.Publish(new VisitorsReachedMiddle(Step));
            yield return StandInTheMiddle();

            Beat = InfirmaryStageBeat.Finished;
            SetAllStatuses("");
            Log("Step 5 is complete");
            EventBus.Publish(new StageCompleted(Step));
            EventBus.Publish(new StageStarted(Step + 1));
        }

        private IEnumerator RunToMiddle(int index)
        {
            _statuses[index] = "Run";
            _visitors[index].RunTo(_middleSpots[index].position);
            yield return CharacterWalk.WaitForArrival(_visitors[index], _middleSpots[index], _settings.WalkTimeout);
            _statuses[index] = "Catch breath";
        }

        /// <summary>Waits for the moment to pass or, if an actor has the order, for the wheelchair to arrive.</summary>
        private IEnumerator StandInTheMiddle()
        {
            while (Time.time < _middleEndTime && !_wheelchair.IsClaimed) yield return null;
            if (!_wheelchair.IsClaimed) yield break;

            while (!_wheelchair.HasStopped) yield return null;
            SetAllStatuses("Shocked");
            yield return new WaitForSeconds(_settings.ShockSeconds);
        }

        private IEnumerator Bang()
        {
            Vector3 restPosition = _staffDoorPanel.localPosition;
            for (int i = 0; i < _settings.Knocks; i++)
            {
                // The panel's blue arrow points into Corridor, towards the visitors.
                _staffDoorPanel.position += _staffDoorPanel.forward * _settings.Shake;
                yield return new WaitForSeconds(_settings.KnockInterval * 0.3f);
                _staffDoorPanel.localPosition = restPosition;
                yield return new WaitForSeconds(_settings.KnockInterval * 0.7f);
            }
        }

        private void SetAllStatuses(string status) => Array.Fill(_statuses, status);

        private bool IsSetUp()
        {
            bool ready = _settings != null && _staffDoorPanel != null && _wheelchair != null && _visitors.Length > 0
                && _middleSpots.Length >= _visitors.Length && _visitors.All(visitor => visitor != null);

            if (!ready)
                Debug.LogError("InfirmaryStage: some Inspector fields are empty, or there are too few markers.", this);
            return ready;
        }

        private void Log(string message)
        {
            if (_logActions) Debug.Log($"[Step 5] {message}", this);
        }
    }
}
