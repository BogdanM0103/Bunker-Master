using System;
using System.Linq;
using BunkerMaster.Actors;
using BunkerMaster.Core;
using UnityEngine;

namespace BunkerMaster.Actions
{
    /// <summary>
    /// The GM sends actors ahead to wait in a room. An actor who is waiting, or still on his way, stays free,
    /// so any other order (lower the bucket, bang on the door) can take him from there.
    /// </summary>
    public class ActorDispatch : MonoBehaviour
    {
        [SerializeField] private Actor[] _actors;
        [SerializeField] private ActorPost _darkZone;
        [SerializeField] private ActorPost _infirmary;

        private int _step = 1;

        public ActorPost DarkZone => _darkZone;
        public ActorPost Infirmary => _infirmary;

        private void OnEnable() => EventBus.Subscribe<StageStarted>(OnStageStarted);

        private void OnDisable() => EventBus.Unsubscribe<StageStarted>(OnStageStarted);

        public bool CanSend(ActorPost post) => _step >= post.FromStep && FindActorFor(post) != null;

        /// <summary>Sends a free actor who isn't already there. Returns false if that isn't possible now.</summary>
        public bool Send(ActorPost post)
        {
            if (!CanSend(post)) return false;

            Actor actor = FindActorFor(post);
            actor.Post = post;
            actor.Motor.WalkTo(post.SpotFor(Array.IndexOf(_actors, actor)).position);
            Debug.Log($"[Send] {actor.name} goes to {post.DisplayName}", this);
            return true;
        }

        // Someone who hasn't been sent anywhere goes first, so a second order doesn't just move the same actor around.
        private Actor FindActorFor(ActorPost post)
        {
            Vector3 spot = post.transform.position;
            Actor unposted = ActorCrew.NearestFree(_actors.Where(actor => actor.Post == null), spot);
            return unposted != null ? unposted : ActorCrew.NearestFree(_actors.Where(actor => actor.Post != post), spot);
        }

        private void OnStageStarted(StageStarted stage) => _step = stage.Step;
    }
}
