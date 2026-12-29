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
    /// Step 7: in Second bathroom the visitors find a plastic tag and a paper, read the paper,
    /// and follow the light back to the Infirmary without stopping in the passage.
    /// Starts on StageStarted(7) and ends by publishing StageStarted(8).
    /// </summary>
    public class TagStage : MonoBehaviour, IVisitorStatuses
    {
        private const int Step = 7;

        // The bar's tasks, in the order of their shares.
        private const int FindTagTask = 0;
        private const int FindPaperTask = 1;
        private const int ReadTask = 2;

        [SerializeField] private TagStageSettings _settings;
        [SerializeField] private VisitorFearMeter _fearMeter;
        [SerializeField, Tooltip("Writes every action to the Console")] private bool _logActions = true;

        [Header("Rooms")]
        [SerializeField] private CharacterMotor[] _visitors;
        [SerializeField, Tooltip("The plastic tag. Its finder keeps it for good")] private KeyItem _tag;
        [SerializeField] private KeyItem _paper;
        [SerializeField, Tooltip("Second bathroom")] private RoomLights _bathroomLights;
        [SerializeField, Tooltip("Unnamed room south")] private RoomLights _passageLights;
        [SerializeField] private RoomLights _infirmaryLights;

        [Header("Markers (the blue arrow is where the character faces)")]
        [SerializeField, Tooltip("Where a visitor stands to find the tag")] private Transform _tagSpot;
        [SerializeField, Tooltip("Where a visitor stands to find the paper")] private Transform _paperSpot;
        [SerializeField, Tooltip("Where the paper is read, one per visitor")] private Transform[] _readingSpots;
        [SerializeField, Tooltip("The doorway from the passage to the Infirmary")] private Transform _passageExit;
        [SerializeField, Tooltip("In the Infirmary, one per visitor")] private Transform[] _infirmarySpots;

        private StageProgress _progress;
        private string[] _statuses = Array.Empty<string>();
        private int _visitorsArrived;

        public TagStageBeat Beat { get; private set; } = TagStageBeat.NotStarted;
        public float Progress => _progress?.Value ?? 0f;
        public IReadOnlyList<CharacterMotor> Visitors => _visitors;

        public string StatusOf(int visitor) => visitor < _statuses.Length ? _statuses[visitor] : "";

        private void OnEnable() => EventBus.Subscribe<StageStarted>(OnStageStarted);

        private void OnDisable() => EventBus.Unsubscribe<StageStarted>(OnStageStarted);

        private void OnStageStarted(StageStarted stage)
        {
            if (stage.Step != Step || Beat != TagStageBeat.NotStarted || !IsSetUp()) return;
            StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            _statuses = new string[_visitors.Length];
            _progress = new StageProgress(_settings.TagShare, _settings.PaperShare, _settings.ReadShare);

            yield return Search();
            yield return ReadPaper();
            yield return FollowLight();
        }

        private IEnumerator Search()
        {
            Beat = TagStageBeat.Searching;

            CharacterMotor tagFinder = Nearest(_visitors, _tagSpot);
            CharacterMotor paperFinder = Nearest(_visitors.Where(visitor => visitor != tagFinder), _paperSpot);
            Log($"{tagFinder.name} goes for the tag and {paperFinder.name} for the paper");

            var searches = new List<Coroutine>();
            for (int i = 0; i < _visitors.Length; i++)
            {
                IEnumerator search;
                if (_visitors[i] == tagFinder)
                    search = Find(i, _tagSpot, "tag", FindTagTask, _settings.FindTagSeconds, _tag);
                else if (_visitors[i] == paperFinder)
                    search = Find(i, _paperSpot, "paper", FindPaperTask, _settings.FindPaperSeconds, _paper);
                else
                    search = Gather(i);
                searches.Add(StartCoroutine(search));
            }

            foreach (Coroutine search in searches) yield return search;
        }

        private IEnumerator Find(int index, Transform spot, string itemName, int task, float calmSeconds, KeyItem item)
        {
            CharacterMotor visitor = _visitors[index];
            _statuses[index] = $"To {itemName}";
            yield return Walk(visitor, spot);

            _statuses[index] = $"Find {itemName}";
            yield return StageWork.Do(_progress, task, calmSeconds, _fearMeter);
            item.GiveTo(visitor);
            Log($"{visitor.name} found the {itemName}");

            yield return Gather(index);
        }

        private IEnumerator Gather(int index)
        {
            _statuses[index] = "Gather";
            yield return Walk(_visitors[index], _readingSpots[index]);
            _statuses[index] = "Wait";
        }

        private IEnumerator ReadPaper()
        {
            Beat = TagStageBeat.Reading;
            SetAllStatuses("Read");
            Log("The visitors read the paper");
            yield return StageWork.Do(_progress, ReadTask, _settings.ReadSeconds, _fearMeter, () => _bathroomLights.IsOn);
        }

        private IEnumerator FollowLight()
        {
            Beat = TagStageBeat.FollowingLight;
            _bathroomLights.TurnOff();
            _passageLights.TurnOff();
            _infirmaryLights.TurnOff();
            SetAllStatuses("Dark");
            Log("The lights go out");

            yield return new WaitForSeconds(_settings.DarkSeconds);

            _passageLights.TurnOn();
            Log("The light shows the way, the visitors follow it to the Infirmary");
            for (int i = 0; i < _visitors.Length; i++) StartCoroutine(GoToInfirmary(i));

            bool isInfirmaryLit = false;
            while (_visitorsArrived < _visitors.Length)
            {
                if (!isInfirmaryLit && _visitors.Any(IsNearPassageExit))
                {
                    _infirmaryLights.TurnOn();
                    isInfirmaryLit = true;
                }

                yield return null;
            }

            // Every room is back to normal, even if no visitor was ever seen near the exit.
            _bathroomLights.TurnOn();
            _infirmaryLights.TurnOn();

            Beat = TagStageBeat.Finished;
            SetAllStatuses("");
            Log("Everyone is in the Infirmary: step 7 is complete");
            EventBus.Publish(new StageCompleted(Step));
            EventBus.Publish(new StageStarted(Step + 1));
        }

        private IEnumerator GoToInfirmary(int index)
        {
            _statuses[index] = "Follow light";
            yield return Walk(_visitors[index], _infirmarySpots[index]);
            _statuses[index] = "Wait";
            _visitorsArrived++;
        }

        private bool IsNearPassageExit(CharacterMotor visitor)
        {
            Vector3 offset = visitor.transform.position - _passageExit.position;
            offset.y = 0f;
            return offset.magnitude <= _settings.LightAheadDistance;
        }

        private static CharacterMotor Nearest(IEnumerable<CharacterMotor> visitors, Transform spot) =>
            visitors.OrderBy(visitor => Vector3.Distance(visitor.transform.position, spot.position)).First();

        private IEnumerator Walk(CharacterMotor visitor, Transform spot)
        {
            visitor.WalkTo(spot.position);
            return CharacterWalk.WaitForArrival(visitor, spot, _settings.WalkTimeout);
        }

        private void SetAllStatuses(string status) => Array.Fill(_statuses, status);

        private bool IsSetUp()
        {
            bool ready = _settings != null && _fearMeter != null && _tag != null && _paper != null
                && _bathroomLights != null && _passageLights != null && _infirmaryLights != null
                && _tagSpot != null && _paperSpot != null && _passageExit != null
                && _visitors.Length >= 2 && _visitors.All(visitor => visitor != null)
                && _readingSpots.Length >= _visitors.Length && _infirmarySpots.Length >= _visitors.Length;

            if (!ready)
                Debug.LogError("TagStage: some Inspector fields are empty, or there are too few visitors or markers.", this);
            return ready;
        }

        private void Log(string message)
        {
            if (_logActions) Debug.Log($"[Step 7] {message}", this);
        }
    }
}
