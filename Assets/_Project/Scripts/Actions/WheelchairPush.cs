using System;
using System.Collections;
using System.Linq;
using BunkerMaster.Actors;
using BunkerMaster.Core;
using BunkerMaster.Rooms;
using UnityEngine;

namespace BunkerMaster.Actions
{
    /// <summary>
    /// Step 5, the actor's side: once the visitors are in the middle of the Infirmary, the GM can order an actor
    /// who was already waiting in the dark zone to push a wheelchair out at them. It works once. He stays in the dark.
    /// </summary>
    public class WheelchairPush : MonoBehaviour
    {
        private const int Step = 5;

        [SerializeField] private WheelchairPushSettings _settings;
        [SerializeField, Tooltip("Any of these can do it, if he is waiting in the dark zone")] private Actor[] _actors;
        [SerializeField, Tooltip("Where he has to be waiting, and where he stays afterwards")] private ActorPost _darkZone;
        [SerializeField] private Wheelchair _wheelchair;
        [SerializeField, Tooltip("In the dark zone, behind the wheelchair. The blue arrow points at the visitors")] private Transform _pushSpot;
        [SerializeField, Tooltip("In the Infirmary, where the wheelchair stops, just in front of the visitors")] private Transform _stopSpot;

        // Only actors who were in the dark zone when the visitors reached the middle. Anyone later is too late.
        private Actor[] _inTime = Array.Empty<Actor>();

        public Actor[] Actors => _actors;
        public bool HasBeenOrdered => _wheelchair.IsClaimed;
        public bool CanOrder => !_wheelchair.IsClaimed && FindActor() != null;

        private void OnEnable()
        {
            EventBus.Subscribe<VisitorsReachedMiddle>(OnVisitorsReachedMiddle);
            EventBus.Subscribe<StageCompleted>(OnStageCompleted);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<VisitorsReachedMiddle>(OnVisitorsReachedMiddle);
            EventBus.Unsubscribe<StageCompleted>(OnStageCompleted);
        }

        /// <summary>Returns false if the order isn't possible now.</summary>
        public bool Order()
        {
            if (!CanOrder) return false;
            Actor actor = FindActor();
            if (!_wheelchair.TryClaim()) return false;
            StartCoroutine(Run(actor));
            return true;
        }

        private IEnumerator Run(Actor actor)
        {
            actor.IsBusy = true;
            actor.Stamina.TrySpend(_settings.StaminaCost);
            actor.Motor.WalkTo(_pushSpot.position);
            yield return CharacterWalk.WaitForArrival(actor.Motor, _pushSpot, _settings.WalkTimeout);

            Debug.Log($"[Wheelchair] {actor.name} pushes it, stamina {actor.Stamina.Value:0}", this);
            yield return _wheelchair.Roll(_stopSpot.position, _settings.RollSpeed);
            EventBus.Publish(new ScareEvent(_wheelchair.transform.position, _settings.Fear));

            Transform waitSpot = _darkZone.SpotFor(Array.IndexOf(_actors, actor));
            actor.Motor.WalkTo(waitSpot.position);
            yield return CharacterWalk.WaitForArrival(actor.Motor, waitSpot, _settings.WalkTimeout);
            actor.IsBusy = false;
            actor.Post = _darkZone;
        }

        private void OnVisitorsReachedMiddle(VisitorsReachedMiddle reached)
        {
            if (reached.Step != Step) return;
            _inTime = _actors.Where(actor => actor.Post == _darkZone && actor.Motor.HasArrived).ToArray();
            Debug.Log(_inTime.Length > 0
                ? $"[Wheelchair] {string.Join(", ", _inTime.Select(actor => actor.name))} can push it now"
                : "[Wheelchair] Nobody is waiting in the dark zone, so it can't be pushed", this);
        }

        private void OnStageCompleted(StageCompleted stage)
        {
            if (stage.Step == Step) _inTime = Array.Empty<Actor>();
        }

        // Someone sent elsewhere since then no longer counts.
        private Actor FindActor() => ActorCrew.NearestFree(
            _inTime.Where(actor => actor.Post == _darkZone), _pushSpot.position, _settings.StaminaCost);
    }
}
