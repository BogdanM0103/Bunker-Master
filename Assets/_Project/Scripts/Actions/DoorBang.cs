using System.Collections;
using System.Linq;
using BunkerMaster.Actors;
using BunkerMaster.Core;
using UnityEngine;

namespace BunkerMaster.Actions
{
    /// <summary>The GM orders a free actor to bang on a door. Only available during one step.</summary>
    public class DoorBang : MonoBehaviour
    {
        [SerializeField] private DoorBangSettings _settings;
        [SerializeField, Tooltip("The step this order belongs to")] private int _step = 2;
        [SerializeField, Tooltip("Any of these can do it, if he is free and has the stamina")] private Actor[] _actors;
        [SerializeField, Tooltip("Where the actor stands. The blue arrow points at the door")] private Transform _bangSpot;
        [SerializeField, Tooltip("The door panel that shakes")] private Transform _panel;

        private bool _isStepActive;
        private bool _isRunning;

        public Actor[] Actors => _actors;
        public bool CanOrder => _isStepActive && !_isRunning && FindFreeActor() != null;

        private void OnEnable()
        {
            EventBus.Subscribe<StageStarted>(OnStageStarted);
            EventBus.Subscribe<StageCompleted>(OnStageCompleted);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<StageStarted>(OnStageStarted);
            EventBus.Unsubscribe<StageCompleted>(OnStageCompleted);
        }

        /// <summary>Returns false if the order isn't possible now.</summary>
        public bool Order()
        {
            if (!CanOrder) return false;
            StartCoroutine(Run(FindFreeActor()));
            return true;
        }

        private IEnumerator Run(Actor actor)
        {
            _isRunning = true;
            actor.IsBusy = true;

            actor.Motor.WalkTo(_bangSpot.position);
            yield return CharacterWalk.WaitForArrival(actor.Motor, _bangSpot, _settings.WalkTimeout);

            // The visitors may have finished the step while he was walking.
            if (_isStepActive && actor.Stamina.TrySpend(_settings.StaminaCost))
            {
                Debug.Log($"[Door] {actor.name} bangs on the door, stamina {actor.Stamina.Value:0}", this);
                EventBus.Publish(new ScareEvent(_bangSpot.position, _settings.Fear));
                yield return Knock();
            }

            actor.IsBusy = false;
            _isRunning = false;
        }

        private IEnumerator Knock()
        {
            Vector3 restPosition = _panel.position;
            for (int i = 0; i < _settings.Knocks; i++)
            {
                _panel.position = restPosition + _bangSpot.forward * _settings.Shake;
                yield return new WaitForSeconds(_settings.KnockInterval * 0.3f);
                _panel.position = restPosition;
                yield return new WaitForSeconds(_settings.KnockInterval * 0.7f);
            }
        }

        // An actor in the hidden passage (step 1) is switched off, so he can't take orders yet.
        private Actor FindFreeActor() =>
            _actors.Where(actor => actor.isActiveAndEnabled && !actor.IsBusy && actor.Stamina.CanSpend(_settings.StaminaCost))
                .OrderBy(actor => Vector3.Distance(actor.transform.position, _bangSpot.position))
                .FirstOrDefault();

        private void OnStageStarted(StageStarted stage) => _isStepActive = stage.Step == _step;

        private void OnStageCompleted(StageCompleted stage)
        {
            if (stage.Step == _step) _isStepActive = false;
        }
    }
}
