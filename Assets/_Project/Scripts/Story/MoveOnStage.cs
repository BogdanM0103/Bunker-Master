using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BunkerMaster.Core;
using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>
    /// A step where the visitors only walk somewhere, such as step 4 (through Corridor to the 3Z door).
    /// Starts on StageStarted(step), and once everyone has arrived it publishes StageStarted(step + 1).
    /// </summary>
    public class MoveOnStage : MonoBehaviour, IVisitorStatuses
    {
        [SerializeField, Min(1)] private int _step = 4;
        [SerializeField, Tooltip("Shown on the overlay")] private string _description = "Through Corridor to the 3Z door";
        [SerializeField, Tooltip("Writes every action to the Console")] private bool _logActions = true;
        [SerializeField] private CharacterMotor[] _visitors;
        [SerializeField, Tooltip("Where each visitor stops. The blue arrow is where they face")] private Transform[] _spots;
        [SerializeField, Min(1f), Tooltip("If a visitor takes longer than this to arrive, move them there so the game can't get stuck")] private float _walkTimeout = 30f;

        private string[] _statuses = Array.Empty<string>();

        public int Step => _step;
        public string Description => _description;
        public bool HasStarted { get; private set; }
        public bool IsFinished { get; private set; }
        public IReadOnlyList<CharacterMotor> Visitors => _visitors;

        public string StatusOf(int visitor) => visitor < _statuses.Length ? _statuses[visitor] : "";

        private void OnEnable() => EventBus.Subscribe<StageStarted>(OnStageStarted);

        private void OnDisable() => EventBus.Unsubscribe<StageStarted>(OnStageStarted);

        private void OnStageStarted(StageStarted stage)
        {
            if (stage.Step != _step || HasStarted) return;
            if (_visitors.Length == 0 || _spots.Length < _visitors.Length || _visitors.Any(visitor => visitor == null))
            {
                Debug.LogError("MoveOnStage: some visitors are missing, or there are fewer spots than visitors.", this);
                return;
            }

            StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            HasStarted = true;
            Log(_description);
            _statuses = new string[_visitors.Length];
            Coroutine[] walks = _visitors.Select((visitor, i) => StartCoroutine(Walk(i))).ToArray();
            foreach (Coroutine walk in walks) yield return walk;

            IsFinished = true;
            Log($"Everyone has arrived: step {_step} is complete");
            EventBus.Publish(new StageCompleted(_step));
            EventBus.Publish(new StageStarted(_step + 1));
        }

        private IEnumerator Walk(int index)
        {
            _statuses[index] = "Walk";
            _visitors[index].WalkTo(_spots[index].position);
            yield return CharacterWalk.WaitForArrival(_visitors[index], _spots[index], _walkTimeout);
            _statuses[index] = "Wait";
        }

        private void Log(string message)
        {
            if (_logActions) Debug.Log($"[Step {_step}] {message}", this);
        }
    }
}
