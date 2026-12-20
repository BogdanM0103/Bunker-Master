using System;
using System.Collections;
using BunkerMaster.Actors;
using BunkerMaster.Core;
using BunkerMaster.Rooms;
using UnityEngine;

namespace BunkerMaster.Actions
{
    /// <summary>
    /// The step 3 handoff: the GM sends a free actor to Second bathroom, then orders him to lower the bucket.
    /// If that doesn't happen in time, the bucket comes down by itself and scares nobody.
    /// </summary>
    public class BucketHandoff : MonoBehaviour
    {
        private const int SendStep = 2;
        private const int LowerStep = 3;

        [SerializeField] private BucketHandoffSettings _settings;
        [SerializeField, Tooltip("Any of these can do it, if he is free")] private Actor[] _actors;
        [SerializeField] private BucketChain _bucket;
        [SerializeField, Tooltip("In Second bathroom, next to the bucket")] private Transform _bucketSpot;
        [SerializeField, Tooltip("Where he waits afterwards")] private ActorPost _darkZone;

        private int _step;
        private bool _isLate;
        private bool _isLowerOrdered;

        public Actor[] Actors => _actors;
        public BucketHandoffState State { get; private set; } = BucketHandoffState.NobodySent;

        public bool CanSend => State == BucketHandoffState.NobodySent && (_step == SendStep || _step == LowerStep)
            && !_bucket.HasDropped && ActorCrew.NearestFree(_actors, _bucketSpot.position) != null;

        public bool CanLower => State == BucketHandoffState.AtTheBucket && _step == LowerStep && !_bucket.HasDropped;

        private void OnEnable() => EventBus.Subscribe<StageStarted>(OnStageStarted);

        private void OnDisable() => EventBus.Unsubscribe<StageStarted>(OnStageStarted);

        /// <summary>Sends the nearest free actor to the bucket. Returns false if that isn't possible now.</summary>
        public bool Send()
        {
            if (!CanSend) return false;
            StartCoroutine(Run(ActorCrew.NearestFree(_actors, _bucketSpot.position)));
            return true;
        }

        /// <summary>Returns false if nobody is at the bucket, or the visitors aren't there yet.</summary>
        public bool Lower()
        {
            if (!CanLower) return false;
            _isLowerOrdered = true;
            return true;
        }

        private void OnStageStarted(StageStarted stage)
        {
            _step = stage.Step;
            if (_step == LowerStep) StartCoroutine(DropByItself());
        }

        private IEnumerator Run(Actor actor)
        {
            actor.IsBusy = true;
            State = BucketHandoffState.OnTheWay;
            Debug.Log($"[Bucket] {actor.name} goes to Second bathroom", this);
            actor.Motor.WalkTo(_bucketSpot.position);
            yield return CharacterWalk.WaitForArrival(actor.Motor, _bucketSpot, _settings.WalkTimeout);

            // Step 3 starts when the visitors reach First bathroom, so after that he is late.
            _isLate = _step >= LowerStep;
            State = BucketHandoffState.AtTheBucket;
            Debug.Log($"[Bucket] {actor.name} is at the bucket, {(_isLate ? "too late" : "on time")}", this);

            while (!_isLowerOrdered && !_bucket.HasDropped) yield return null;
            if (!_bucket.HasDropped) yield return LowerBucket(actor);

            State = BucketHandoffState.GoingToDarkZone;
            Transform waitSpot = _darkZone.SpotFor(Array.IndexOf(_actors, actor));
            actor.Motor.WalkTo(waitSpot.position);
            yield return CharacterWalk.WaitForArrival(actor.Motor, waitSpot, _settings.WalkTimeout);
            actor.IsBusy = false;
            actor.Post = _darkZone;
            State = BucketHandoffState.Done;
        }

        private IEnumerator LowerBucket(Actor actor)
        {
            _bucket.Drop();
            while (!_bucket.IsDown) yield return null;

            float fear = _settings.FearFor(_isLate);
            Debug.Log($"[Bucket] {actor.name} lowered the bucket, fear +{fear:0}", this);
            EventBus.Publish(new ScareEvent(_bucket.transform.position, fear));
        }

        private IEnumerator DropByItself()
        {
            yield return new WaitForSeconds(_settings.FallbackSeconds);
            if (_bucket.HasDropped) yield break;
            Debug.Log("[Bucket] Nobody lowered it: the bucket comes down by itself, no scare", this);
            _bucket.Drop();
        }
    }
}
