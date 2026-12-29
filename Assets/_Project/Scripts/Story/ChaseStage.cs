using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BunkerMaster.Actors;
using BunkerMaster.Core;
using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>
    /// A step where an actor chases the visitors into the next room, such as step 8 (Constantin, from the Infirmary
    /// to Corridor). With a jump-out spot there is a calm moment and a big scare first.
    /// Starts on StageStarted(step), and once everyone has arrived it publishes StageStarted(step + 1).
    /// </summary>
    public class ChaseStage : MonoBehaviour, IVisitorStatuses
    {
        [SerializeField] private ChaseStageSettings _settings;
        [SerializeField, Min(1)] private int _step = 8;
        [SerializeField, Tooltip("Shown on the overlay")] private string _description = "Constantin chases them to Corridor";
        [SerializeField, Tooltip("Writes every action to the Console")] private bool _logActions = true;
        [SerializeField] private CharacterMotor[] _visitors;
        [SerializeField, Tooltip("Where each visitor stops. The blue arrow is where they face")] private Transform[] _visitorSpots;
        [SerializeField, Tooltip("The actor who chases them")] private Actor _chaser;
        [SerializeField, Tooltip("Where he jumps out to, at the visitors. Leave empty if he is already chasing them")] private Transform _jumpOutSpot;
        [SerializeField, Tooltip("Where he stops at the end of the chase")] private Transform _chaserSpot;
        [SerializeField, Min(0f), Tooltip("Seconds the visitors stand still at the end, when an ambush can be ordered; 0 = none")] private float _pauseSeconds = 0f;

        private string[] _statuses = Array.Empty<string>();
        private int _visitorsRunning;
        private float _pauseEndsAt;
        private float _jumpOutAt;
        private bool _isJumpOutOrdered;

        public int Step => _step;
        public string Description => _description;
        public ChaseStageBeat Beat { get; private set; } = ChaseStageBeat.NotStarted;
        public IReadOnlyList<CharacterMotor> Visitors => _visitors;

        /// <summary>Seconds the visitors still stand at the end of the chase, or 0 outside that pause.</summary>
        public float PauseSecondsLeft => Beat == ChaseStageBeat.Pausing ? Mathf.Max(0f, _pauseEndsAt - Time.time) : 0f;

        public string StatusOf(int visitor) => visitor < _statuses.Length ? _statuses[visitor] : "";

        /// <summary>True while the visitors are calm and the GM hasn't ordered the jump-out yet.</summary>
        public bool CanOrderJumpOut => Beat == ChaseStageBeat.Calm && !_isJumpOutOrdered;

        /// <summary>Seconds until he jumps out by himself, or 0 outside the calm moment.</summary>
        public float JumpOutSecondsLeft => Beat == ChaseStageBeat.Calm ? Mathf.Max(0f, _jumpOutAt - Time.time) : 0f;

        /// <summary>The GM's order to jump out now. Returns false if that isn't possible.</summary>
        public bool OrderJumpOut()
        {
            if (!CanOrderJumpOut) return false;
            _isJumpOutOrdered = true;
            return true;
        }

        private void OnEnable() => EventBus.Subscribe<StageStarted>(OnStageStarted);

        private void OnDisable() => EventBus.Unsubscribe<StageStarted>(OnStageStarted);

        private void OnStageStarted(StageStarted stage)
        {
            if (stage.Step != _step || Beat != ChaseStageBeat.NotStarted || !IsSetUp()) return;
            StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            _statuses = new string[_visitors.Length];
            // Stays true after the step: the chase goes on in the next one, so the GM can't send him away.
            _chaser.IsBusy = true;
            Log(_description);

            if (_jumpOutSpot != null) yield return JumpOut();
            yield return Chase();
            if (_pauseSeconds > 0f) yield return Pause();

            Beat = ChaseStageBeat.Finished;
            Log($"Everyone has arrived: step {_step} is complete");
            EventBus.Publish(new StageCompleted(_step));
            EventBus.Publish(new StageStarted(_step + 1));
        }

        private IEnumerator JumpOut()
        {
            Beat = ChaseStageBeat.Calm;
            SetAllStatuses("Catch breath");
            _jumpOutAt = Time.time + _settings.JumpOutAfterSeconds;
            while (!_isJumpOutOrdered && Time.time < _jumpOutAt) yield return null;

            Beat = ChaseStageBeat.JumpingOut;
            Log($"{_chaser.name} bursts out {(_isJumpOutOrdered ? "on the GM's order" : "by himself")}");
            _chaser.Motor.RunTo(_jumpOutSpot.position);
            yield return CharacterWalk.WaitForArrival(_chaser.Motor, _jumpOutSpot, _settings.WalkTimeout);
            EventBus.Publish(new ScareEvent(_chaser.transform.position, _settings.JumpOutFear));
            SetAllStatuses("Startled");
            yield return new WaitForSeconds(_settings.ReactSeconds);
        }

        private IEnumerator Chase()
        {
            Beat = ChaseStageBeat.Chasing;
            Log($"The visitors run, {_chaser.name} is after them");
            _visitorsRunning = _visitors.Length;
            Coroutine[] runs = _visitors.Select((visitor, i) => StartCoroutine(RunAway(i))).ToArray();
            Coroutine chaserRun = StartCoroutine(RunAfter());
            StartCoroutine(FrightenWhileRunning());

            foreach (Coroutine run in runs) yield return run;
            yield return chaserRun;
        }

        private IEnumerator Pause()
        {
            Beat = ChaseStageBeat.Pausing;
            _pauseEndsAt = Time.time + _pauseSeconds;
            SetAllStatuses("Catch breath");
            Log("The visitors stop in the middle of the room");
            EventBus.Publish(new VisitorsReachedMiddle(_step));
            yield return new WaitForSeconds(_pauseSeconds);
        }

        private IEnumerator RunAway(int index)
        {
            _statuses[index] = "Run";
            _visitors[index].RunTo(_visitorSpots[index].position);
            yield return CharacterWalk.WaitForArrival(_visitors[index], _visitorSpots[index], _settings.WalkTimeout);
            _statuses[index] = "Wait";
            _visitorsRunning--;
        }

        private IEnumerator RunAfter()
        {
            yield return new WaitForSeconds(_settings.HeadStartSeconds);
            _chaser.Motor.RunTo(_chaserSpot.position);
            yield return CharacterWalk.WaitForArrival(_chaser.Motor, _chaserSpot, _settings.WalkTimeout);
        }

        private IEnumerator FrightenWhileRunning()
        {
            while (true)
            {
                yield return new WaitForSeconds(1f);
                if (_visitorsRunning == 0) yield break;
                EventBus.Publish(new ScareEvent(_chaser.transform.position, _settings.ChaseFearPerSecond));
            }
        }

        private void SetAllStatuses(string status) => Array.Fill(_statuses, status);

        private bool IsSetUp()
        {
            bool ready = _settings != null && _chaser != null && _chaserSpot != null && _visitors.Length > 0
                && _visitorSpots.Length >= _visitors.Length && _visitors.All(visitor => visitor != null)
                && _visitorSpots.Take(_visitors.Length).All(spot => spot != null);

            if (!ready)
                Debug.LogError("ChaseStage: some Inspector fields are empty, or there are too few markers.", this);
            return ready;
        }

        private void Log(string message)
        {
            if (_logActions) Debug.Log($"[Step {_step}] {message}", this);
        }
    }
}
