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
    /// Step 3, the visitors' side: they wait for the bucket, one takes the key, they bring it to the Corridor door and unlock it.
    /// Scared visitors can fumble and drop the key. The door stays open, and step 4 is the walk through it.
    /// Starts on StageStarted(3) and ends by publishing StageStarted(4). The actor's side is BucketHandoff.
    /// </summary>
    public class BucketStage : MonoBehaviour, IVisitorStatuses
    {
        private const int Step = 3;
        private const int TakeKeyTask = 0;
        private const int BringBackTask = 1;
        private const int UnlockTask = 2;

        [SerializeField] private BucketStageSettings _settings;
        [SerializeField] private VisitorFearMeter _fearMeter;
        [SerializeField, Tooltip("Writes every action to the Console")] private bool _logActions = true;

        [Header("Room")]
        [SerializeField] private CharacterMotor[] _visitors;
        [SerializeField] private BucketChain _bucket;
        [SerializeField] private KeyItem _key;
        [SerializeField, Tooltip("The door to Corridor, unlocked and opened at the end")] private LockedDoor _corridorDoor;
        [SerializeField, Tooltip("Starting room lights. Unlocking pauses while the GM has cut them")] private RoomLights _doorRoomLights;

        [Header("Markers (the blue arrow is where the character faces)")]
        [SerializeField, Tooltip("In First bathroom, one per visitor")] private Transform[] _bathroomSpots;
        [SerializeField, Tooltip("Next to the bucket")] private Transform _takeKeySpot;
        [SerializeField, Tooltip("In Starting room at the Corridor door. The first one is for the visitor with the key")] private Transform[] _doorSpots;

        private StageProgress _progress;
        private string[] _statuses = Array.Empty<string>();

        public BucketStageBeat Beat { get; private set; } = BucketStageBeat.NotStarted;
        public float Progress => _progress?.Value ?? 0f;
        public IReadOnlyList<CharacterMotor> Visitors => _visitors;

        public string StatusOf(int visitor) => visitor < _statuses.Length ? _statuses[visitor] : "";

        private void OnEnable() => EventBus.Subscribe<StageStarted>(OnStageStarted);

        private void OnDisable() => EventBus.Unsubscribe<StageStarted>(OnStageStarted);

        private void OnStageStarted(StageStarted stage)
        {
            if (stage.Step != Step || Beat != BucketStageBeat.NotStarted || !IsSetUp()) return;
            StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            _statuses = new string[_visitors.Length];
            _progress = new StageProgress(_settings.TakeKeyShare, _settings.BringBackShare, _settings.UnlockShare);

            yield return WaitForBucket();
            yield return TakeKey();
            yield return BringKeyBack();
            yield return Unlock();

            Beat = BucketStageBeat.Finished;
            SetAllStatuses("");
            Log("The Corridor door is open: step 3 is complete");
            EventBus.Publish(new StageCompleted(Step));
            EventBus.Publish(new StageStarted(Step + 1));
        }

        private IEnumerator WaitForBucket()
        {
            Beat = BucketStageBeat.WaitingForBucket;
            SetAllStatuses("Wait");
            Log("The visitors come into First bathroom");
            Coroutine[] walks = _visitors.Select((visitor, i) => StartCoroutine(Walk(visitor, _bathroomSpots[i]))).ToArray();

            // Everyone gets to finish walking in, even if the bucket is already down.
            foreach (Coroutine walk in walks) yield return walk;
            while (!_bucket.IsDown) yield return null;
        }

        private IEnumerator TakeKey()
        {
            Beat = BucketStageBeat.TakingKey;
            CharacterMotor nearest = _visitors
                .OrderBy(visitor => Vector3.Distance(visitor.transform.position, _takeKeySpot.position)).First();
            int index = Array.IndexOf(_visitors, nearest);

            Log($"The bucket is down, {nearest.name} goes to it");
            _statuses[index] = "To bucket";
            yield return Walk(nearest, _takeKeySpot);
            _statuses[index] = "Take key";
            yield return StageWork.Do(_progress, TakeKeyTask, _settings.TakeKeySeconds, _fearMeter);

            _key.GiveTo(nearest);
            Log($"{nearest.name} has the key");
        }

        private IEnumerator BringKeyBack()
        {
            Beat = BucketStageBeat.Returning;
            SetAllStatuses("Return");
            CharacterMotor carrier = _key.Carrier;
            _statuses[Array.IndexOf(_visitors, carrier)] = "Carry key";

            int spot = 1;
            foreach (CharacterMotor visitor in _visitors)
            {
                if (visitor != carrier) StartCoroutine(Walk(visitor, _doorSpots[spot++]));
            }

            Coroutine progress = StartCoroutine(FillOnTheWay(carrier));
            yield return Walk(carrier, _doorSpots[0]);
            StopCoroutine(progress);
            _progress.Work(BringBackTask, 1f);
        }

        private IEnumerator Unlock()
        {
            Beat = BucketStageBeat.Unlocking;
            SetAllStatuses("Wait");
            CharacterMotor carrier = _key.Carrier;
            int index = Array.IndexOf(_visitors, carrier);
            Log($"{carrier.name} unlocks the Corridor door");

            while (!_progress.IsDone(UnlockTask))
            {
                bool canSee = _doorRoomLights == null || _doorRoomLights.IsOn;
                _statuses[index] = canSee ? "Unlock" : "Unlock (dark)";
                if (canSee)
                {
                    float fear = _fearMeter.Value;
                    _progress.Work(UnlockTask, Time.deltaTime * FearModel.SearchEfficiency(fear) / _settings.UnlockSeconds);
                    float fumble = FearModel.FumbleChance(fear, _settings.FumbleChanceWhenTerrified) * Time.deltaTime;
                    if (!_progress.IsDone(UnlockTask) && UnityEngine.Random.value < fumble) yield return FumbleKey(carrier, index);
                }

                yield return null;
            }

            if (_corridorDoor == null) yield break;
            _corridorDoor.Unlock();
            _corridorDoor.TryOpen();
        }

        private IEnumerator FumbleKey(CharacterMotor carrier, int index)
        {
            Log($"{carrier.name} fumbles and drops the key");
            _key.Drop(carrier.transform.position + carrier.transform.forward * 0.35f);
            _statuses[index] = "Dropped key";
            yield return new WaitForSeconds(_settings.PickUpSeconds / FearModel.SearchEfficiency(_fearMeter.Value));
            _key.GiveTo(carrier);
        }

        /// <summary>Fills the bar by how much of the way back is done.</summary>
        private IEnumerator FillOnTheWay(CharacterMotor carrier)
        {
            while (!carrier.HasPath) yield return null;

            float wholeWay = carrier.DistanceLeft;
            float done = 0f;
            while (wholeWay > 0f)
            {
                // Stops just short of full: only arriving completes the task.
                float now = Mathf.Min(0.99f, 1f - carrier.DistanceLeft / wholeWay);
                if (now > done)
                {
                    _progress.Work(BringBackTask, now - done);
                    done = now;
                }

                yield return null;
            }
        }

        private IEnumerator Walk(CharacterMotor visitor, Transform spot)
        {
            visitor.WalkTo(spot.position);
            return CharacterWalk.WaitForArrival(visitor, spot, _settings.WalkTimeout);
        }

        private void SetAllStatuses(string status) => Array.Fill(_statuses, status);

        private bool IsSetUp()
        {
            bool ready = _settings != null && _fearMeter != null && _bucket != null && _key != null && _takeKeySpot != null
                && _visitors.Length > 0 && _bathroomSpots.Length >= _visitors.Length && _doorSpots.Length >= _visitors.Length
                && _visitors.All(visitor => visitor != null);

            if (!ready)
                Debug.LogError("BucketStage: some Inspector fields are empty, or there are too few markers.", this);
            return ready;
        }

        private void Log(string message)
        {
            if (_logActions) Debug.Log($"[Step 3] {message}", this);
        }
    }
}
