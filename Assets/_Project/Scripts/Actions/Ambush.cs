using System;
using System.Collections;
using System.Linq;
using BunkerMaster.Actors;
using BunkerMaster.Core;
using UnityEngine;

namespace BunkerMaster.Actions
{
    /// <summary>
    /// Step 9, the actor's side: once the visitors stop in the middle of the room, the GM can order an actor who was
    /// already hiding there to jump out at them. It works once. Afterwards he goes back into hiding.
    /// </summary>
    public class Ambush : MonoBehaviour
    {
        [SerializeField] private AmbushSettings _settings;
        [SerializeField, Min(1)] private int _step = 9;
        [SerializeField, Tooltip("Any of these can do it, if he is waiting in the hiding place")] private Actor[] _actors;
        [SerializeField, Tooltip("Where he has to be waiting, and where he goes back afterwards")] private ActorPost _hidingPlace;
        [SerializeField, Tooltip("Just in front of the visitors. The blue arrow points at them")] private Transform _ambushSpot;

        // Only actors who were hiding when the visitors reached the middle. Anyone later is too late.
        private Actor[] _inTime = Array.Empty<Actor>();

        public bool HasBeenOrdered { get; private set; }
        public bool CanOrder => !HasBeenOrdered && FindActor() != null;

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
            HasBeenOrdered = true;
            StartCoroutine(Run(actor));
            return true;
        }

        private IEnumerator Run(Actor actor)
        {
            actor.IsBusy = true;
            actor.Stamina.TrySpend(_settings.StaminaCost);
            Debug.Log($"[Ambush] {actor.name} jumps out, stamina {actor.Stamina.Value:0}", this);
            actor.Motor.RunTo(_ambushSpot.position);
            yield return CharacterWalk.WaitForArrival(actor.Motor, _ambushSpot, _settings.WalkTimeout);
            EventBus.Publish(new ScareEvent(actor.transform.position, _settings.Fear));
            yield return new WaitForSeconds(_settings.StaySeconds);

            Transform hidingSpot = _hidingPlace.SpotFor(Array.IndexOf(_actors, actor));
            actor.Motor.WalkTo(hidingSpot.position);
            yield return CharacterWalk.WaitForArrival(actor.Motor, hidingSpot, _settings.WalkTimeout);
            // In this order: becoming busy clears the post, so it is set again only once he is free.
            actor.IsBusy = false;
            actor.Post = _hidingPlace;
            Debug.Log($"[Ambush] {actor.name} is hiding again", this);
        }

        private void OnVisitorsReachedMiddle(VisitorsReachedMiddle reached)
        {
            if (reached.Step != _step) return;
            _inTime = _actors.Where(actor => actor.Post == _hidingPlace && actor.Motor.HasArrived).ToArray();
            Debug.Log(_inTime.Length > 0
                ? $"[Ambush] {string.Join(", ", _inTime.Select(actor => actor.name))} can jump out now"
                : "[Ambush] Nobody is hiding in the room, so there is no ambush", this);
        }

        private void OnStageCompleted(StageCompleted stage)
        {
            if (stage.Step == _step) _inTime = Array.Empty<Actor>();
        }

        // Someone sent elsewhere since then no longer counts.
        private Actor FindActor() => ActorCrew.NearestFree(
            _inTime.Where(actor => actor.Post == _hidingPlace), _ambushSpot.position, _settings.StaminaCost);
    }
}
