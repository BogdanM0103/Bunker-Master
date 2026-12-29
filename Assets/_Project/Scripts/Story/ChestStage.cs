using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BunkerMaster.Core;
using BunkerMaster.Rooms;
using BunkerMaster.Visitors;
using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>
    /// Step 10: the visitors run into First bathroom and one of them opens the chest. While an actor attacks,
    /// that visitor leaves the chest. Starts on StageStarted(10) and ends by publishing StageStarted(11).
    /// </summary>
    public class ChestStage : MonoBehaviour, IVisitorStatuses
    {
        private const int Step = 10;

        // The bar's tasks, in the order of their shares.
        private const int CodeTask = 0;
        private const int LockTask = 1;

        [SerializeField] private ChestStageSettings _settings;
        [SerializeField] private VisitorFearMeter _fearMeter;
        [SerializeField, Tooltip("Writes every action to the Console")] private bool _logActions = true;
        [SerializeField] private CharacterMotor[] _visitors;
        [SerializeField] private ItemBox _chest;
        [SerializeField, Tooltip("First bathroom")] private RoomLights _lights;
        [SerializeField, Tooltip("Where they run to, and flee back to, one per visitor")] private Transform[] _fleeSpots;

        private StageProgress _progress;
        private string[] _statuses = Array.Empty<string>();
        private int _worker = -1;
        private Coroutine _walk;
        private bool _isAtChest;
        private bool _isUnderAttack;
        private bool _isScareFlopped;

        public ChestStageBeat Beat { get; private set; } = ChestStageBeat.NotStarted;
        public float Progress => _progress?.Value ?? 0f;
        public IReadOnlyList<CharacterMotor> Visitors => _visitors;

        public string StatusOf(int visitor)
        {
            if (visitor >= _statuses.Length) return "";
            if (_isUnderAttack && Beat != ChestStageBeat.Finished)
                return !_isScareFlopped ? "Flee" : visitor % 2 == 0 ? "Laugh" : "Cringe";
            if (visitor == _worker && _isAtChest && Beat != ChestStageBeat.Finished)
                return Beat == ChestStageBeat.OpeningLock ? "Open lock" : "Work out code";
            return _statuses[visitor];
        }

        private void OnEnable()
        {
            EventBus.Subscribe<StageStarted>(OnStageStarted);
            EventBus.Subscribe<AttackStarted>(OnAttackStarted);
            EventBus.Subscribe<AttackEnded>(OnAttackEnded);
            EventBus.Subscribe<ScareFlopped>(OnScareFlopped);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<StageStarted>(OnStageStarted);
            EventBus.Unsubscribe<AttackStarted>(OnAttackStarted);
            EventBus.Unsubscribe<AttackEnded>(OnAttackEnded);
            EventBus.Unsubscribe<ScareFlopped>(OnScareFlopped);
        }

        private void OnStageStarted(StageStarted stage)
        {
            if (stage.Step != Step || Beat != ChestStageBeat.NotStarted || !IsSetUp()) return;
            StartCoroutine(Run());
        }

        private void OnAttackStarted(AttackStarted attack)
        {
            if (attack.Step != Step) return;
            _isUnderAttack = true;
            // Before a worker is chosen, or after the step, there is nobody to pull away from the chest.
            if (_worker < 0 || Beat == ChestStageBeat.Finished) return;
            Log($"{_visitors[_worker].name} flees from the chest");
            FleeFromChest();
        }

        private void OnAttackEnded(AttackEnded attack)
        {
            if (attack.Step != Step) return;
            _isUnderAttack = false;
            _isScareFlopped = false;
            if (_worker < 0 || Beat == ChestStageBeat.Finished) return;
            Log($"{_visitors[_worker].name} goes back to the chest");
            GoToChest();
        }

        private void OnScareFlopped(ScareFlopped scare)
        {
            if (scare.Step == Step) _isScareFlopped = true;
        }

        private IEnumerator Run()
        {
            _statuses = new string[_visitors.Length];
            _progress = new StageProgress(_settings.CodeShare, _settings.LockShare);

            yield return RunIn();
            yield return OpenChest();
        }

        private IEnumerator RunIn()
        {
            Beat = ChestStageBeat.RunningIn;
            Log("The visitors run into the room");
            Coroutine[] runs = _visitors.Select((visitor, i) => StartCoroutine(RunAway(i))).ToArray();
            foreach (Coroutine run in runs) yield return run;
        }

        private IEnumerator RunAway(int index)
        {
            _statuses[index] = "Run";
            _visitors[index].RunTo(_fleeSpots[index].position);
            yield return CharacterWalk.WaitForArrival(_visitors[index], _fleeSpots[index], _settings.WalkTimeout);
            _statuses[index] = "Wait";
        }

        private IEnumerator OpenChest()
        {
            Beat = ChestStageBeat.WorkingOutCode;
            _worker = Enumerable.Range(0, _visitors.Length)
                .OrderBy(i => Vector3.Distance(_visitors[i].transform.position, _chest.UseSpot.position))
                .First();
            Log($"{_visitors[_worker].name} goes to the chest");
            if (!_isUnderAttack) GoToChest();

            yield return StageWork.Do(_progress, CodeTask, _settings.CodeSeconds, _fearMeter, CanWork);
            Beat = ChestStageBeat.OpeningLock;
            Log("The code is worked out");
            yield return StageWork.Do(_progress, LockTask, _settings.LockSeconds, _fearMeter, CanWork);

            _chest.Open();
            Log("The chest is open");
            yield return new WaitForSeconds(_chest.OpenSeconds);
            // An attack can start while the lid opens: the content is taken once the worker is back.
            yield return new WaitUntil(() => _isAtChest && !_isUnderAttack);

            if (_chest.Content != null)
            {
                _chest.Content.GiveTo(_visitors[_worker]);
                Log($"{_visitors[_worker].name} takes the {_chest.Content.name}");
            }

            Beat = ChestStageBeat.Finished;
            SetAllStatuses("");
            Log("Step 10 is complete");
            EventBus.Publish(new StageCompleted(Step));
            EventBus.Publish(new StageStarted(Step + 1));
        }

        private bool CanWork() => _isAtChest && !_isUnderAttack && _lights.IsOn;

        private void GoToChest()
        {
            StopWalking();
            _statuses[_worker] = "To chest";
            _visitors[_worker].WalkTo(_chest.UseSpot.position);
            _walk = StartCoroutine(Arrive(_chest.UseSpot, true));
        }

        private void FleeFromChest()
        {
            StopWalking();
            _statuses[_worker] = "Wait";
            _visitors[_worker].RunTo(_fleeSpots[_worker].position);
            _walk = StartCoroutine(Arrive(_fleeSpots[_worker], false));
        }

        private void StopWalking()
        {
            _isAtChest = false;
            if (_walk != null) StopCoroutine(_walk);
        }

        // Steps through the wait itself, so that stopping this coroutine also stops the wait.
        private IEnumerator Arrive(Transform spot, bool isChest)
        {
            IEnumerator arrival = CharacterWalk.WaitForArrival(_visitors[_worker], spot, _settings.WalkTimeout);
            while (arrival.MoveNext()) yield return arrival.Current;
            _isAtChest = isChest;
        }

        private void SetAllStatuses(string status) => Array.Fill(_statuses, status);

        private bool IsSetUp()
        {
            bool ready = _settings != null && _fearMeter != null && _lights != null
                && _chest != null && _chest.UseSpot != null
                && _visitors.Length > 0 && _visitors.All(visitor => visitor != null)
                && _fleeSpots.Length >= _visitors.Length && _fleeSpots.Take(_visitors.Length).All(spot => spot != null);

            if (!ready)
                Debug.LogError("ChestStage: some Inspector fields are empty, or there are too few markers.", this);
            return ready;
        }

        private void Log(string message)
        {
            if (_logActions) Debug.Log($"[Step 10] {message}", this);
        }
    }
}
