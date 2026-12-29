using System;
using System.Collections;
using System.Linq;
using BunkerMaster.Actors;
using BunkerMaster.Core;
using UnityEngine;

namespace BunkerMaster.Actions
{
    /// <summary>When a step starts, each listed actor walks to his post and waits there.</summary>
    public class ActorsTakePlaces : MonoBehaviour
    {
        [Serializable]
        private struct Place
        {
            [SerializeField] private Actor _actor;
            [SerializeField, Tooltip("Where he goes to wait. He takes its first spot")] private ActorPost _post;

            public Actor Actor => _actor;
            public ActorPost Post => _post;
        }

        [SerializeField, Tooltip("The actors leave when this step starts")] private int _onStep = 7;
        [SerializeField] private Place[] _places;
        [SerializeField, Min(1f), Tooltip("If an actor takes longer than this, he is moved there")] private float _walkTimeout = 60f;

        private bool _hasStarted;

        public Actor[] Actors { get; private set; } = Array.Empty<Actor>();

        private void Awake() => Actors = _places.Select(place => place.Actor).Where(actor => actor != null).ToArray();

        private void OnEnable() => EventBus.Subscribe<StageStarted>(OnStageStarted);

        private void OnDisable() => EventBus.Unsubscribe<StageStarted>(OnStageStarted);

        private void OnStageStarted(StageStarted stage)
        {
            if (stage.Step != _onStep || _hasStarted) return;
            _hasStarted = true;

            foreach (Place place in _places)
            {
                if (place.Actor == null || place.Post == null)
                    Debug.LogError("ActorsTakePlaces: an entry has no actor or no post.", this);
                else
                    StartCoroutine(TakePlace(place.Actor, place.Post));
            }
        }

        private IEnumerator TakePlace(Actor actor, ActorPost post)
        {
            // Not Actor.GoWaitAt: that closes the 3Z door, and these actors go through Corridor.
            Transform spot = post.SpotFor(0);
            actor.IsBusy = true;
            Debug.Log($"[Places] {actor.name} goes to {post.DisplayName}", this);
            actor.Motor.WalkTo(spot.position);
            yield return CharacterWalk.WaitForArrival(actor.Motor, spot, _walkTimeout);

            actor.IsBusy = false;
            actor.Post = post;
            Debug.Log($"[Places] {actor.name} is in {post.DisplayName}", this);
        }
    }
}
