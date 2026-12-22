using System.Collections;
using System.Linq;
using BunkerMaster.Actors;
using BunkerMaster.Core;
using UnityEngine;

namespace BunkerMaster.Actions
{
    /// <summary>
    /// The GM orders a free actor to bang on a door, from the first step until the door is opened.
    /// An actor still standing there when the visitors open it is caught, and walks back to the GM room.
    /// </summary>
    public class DoorBang : MonoBehaviour
    {
        [SerializeField] private DoorBangSettings _settings;
        [SerializeField, Tooltip("The first step the order can be given in")] private int _step = 2;
        [SerializeField, Tooltip("The last step. The order ends when this step is completed, which is when the door opens")] private int _lastStep = 3;
        [SerializeField, Tooltip("Any of these can do it, if he is free and has the stamina")] private Actor[] _actors;
        [SerializeField, Tooltip("Where the actor stands. The blue arrow points at the door")] private Transform _bangSpot;
        [SerializeField, Tooltip("The door panel that shakes")] private Transform _panel;
        [SerializeField, Tooltip("Where a caught actor walks back to. Empty: he stays where he is")] private Transform _gmRoomSpot;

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

            // The door was opened while he was on his way or knocking.
            if (!_isStepActive) WalkBack(actor);
        }

        private void OnDoorOpened()
        {
            Actor[] caught = _actors
                .Where(actor => actor.isActiveAndEnabled && actor.Post == null
                    && Vector3.Distance(actor.transform.position, _bangSpot.position) <= _settings.CaughtDistance)
                .ToArray();
            if (caught.Length == 0) return;

            Debug.Log($"[Door] The visitors open the door and catch {string.Join(", ", caught.Select(actor => actor.name))}", this);
            EventBus.Publish(new ScareEvent(_bangSpot.position, _settings.CaughtFear));

            // A busy actor finishes first: Run sends him back.
            foreach (Actor actor in caught.Where(actor => !actor.IsBusy)) WalkBack(actor);
        }

        private void WalkBack(Actor actor)
        {
            if (_gmRoomSpot == null) return;
            actor.Post = null;
            actor.Motor.WalkTo(_gmRoomSpot.position);
        }

        private IEnumerator Knock()
        {
            // Local position, so the panel is still in its frame if the door swings open during a knock.
            Vector3 restPosition = _panel.localPosition;
            for (int i = 0; i < _settings.Knocks && _isStepActive; i++)
            {
                _panel.position += _bangSpot.forward * _settings.Shake;
                yield return new WaitForSeconds(_settings.KnockInterval * 0.3f);
                _panel.localPosition = restPosition;
                yield return new WaitForSeconds(_settings.KnockInterval * 0.7f);
            }
        }

        private Actor FindFreeActor() => ActorCrew.NearestFree(_actors, _bangSpot.position, _settings.StaminaCost);

        private void OnStageStarted(StageStarted stage) => _isStepActive = stage.Step >= _step && stage.Step <= _lastStep;

        private void OnStageCompleted(StageCompleted stage)
        {
            if (stage.Step != _lastStep) return;
            _isStepActive = false;
            OnDoorOpened();
        }
    }
}
