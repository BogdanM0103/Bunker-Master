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
    /// Step 2: the visitors find the paper pieces, read the paper, pull the lever and leave for First bathroom.
    /// Starts on StageStarted(2) and ends by publishing StageStarted(3).
    /// </summary>
    public class PaperStage : MonoBehaviour, IVisitorStatuses
    {
        private const int Step = 2;

        [SerializeField] private PaperStageSettings _settings;
        [SerializeField] private VisitorFearMeter _fearMeter;
        [SerializeField, Tooltip("Writes every action to the Console")] private bool _logActions = true;

        [Header("Room")]
        [SerializeField] private CharacterMotor[] _visitors;
        [SerializeField] private PaperSearch _search;
        [SerializeField] private Lever _lever;
        [SerializeField] private RoomLights _lights;
        [SerializeField, Tooltip("NavMesh area on the doorway. Closed to the visitors until every piece is found")] private string _exitArea = "StartingRoomExit";

        [Header("Markers (the blue arrow is where the character faces)")]
        [SerializeField, Tooltip("Around the paper, one per visitor")] private Transform[] _readingSpots;
        [SerializeField, Tooltip("On the floor in the light, one per paper piece")] private Transform[] _paperSpots;
        [SerializeField, Tooltip("In First bathroom, one per visitor")] private Transform[] _bathroomSpots;

        private StageProgress _progress;
        private string[] _statuses = Array.Empty<string>();
        private int _visitorsGathered;

        // The bar's tasks are the pieces first, then reading, then the lever.
        private int ReadTask => PiecesTotal;
        private int LeverTask => PiecesTotal + 1;

        public PaperStageBeat Beat { get; private set; } = PaperStageBeat.NotStarted;
        public float Progress => _progress?.Value ?? 0f;
        public int PiecesFound => _search.PiecesFound;
        public int PiecesTotal => _search.Clues.Count;
        public IReadOnlyList<CharacterMotor> Visitors => _visitors;

        public string StatusOf(int visitor) => visitor < _statuses.Length ? _statuses[visitor] : "";

        private void OnEnable() => EventBus.Subscribe<StageStarted>(OnStageStarted);

        private void OnDisable() => EventBus.Unsubscribe<StageStarted>(OnStageStarted);

        private void Start() => SetExitOpen(false);

        private void OnStageStarted(StageStarted stage)
        {
            if (stage.Step != Step || Beat != PaperStageBeat.NotStarted || !IsSetUp()) return;
            StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            _statuses = new string[_visitors.Length];
            _progress = new StageProgress(_search.Clues.Select(_ => _settings.PieceShare)
                .Append(_settings.ReadShare).Append(_settings.LeverShare).ToArray());

            yield return FindPieces();
            yield return ReadPaper();
            yield return PullLever();
            yield return Leave();
        }

        private IEnumerator FindPieces()
        {
            Beat = PaperStageBeat.Searching;
            Log("The visitors spread out and search");

            _search.Begin(_progress);
            for (int i = 0; i < _visitors.Length; i++) StartCoroutine(SearchThenGather(i));

            while (!_search.AllFound) yield return null;
            SetExitOpen(true);
            Log("All pieces found: the way out is open to the visitors");

            while (_visitorsGathered < _visitors.Length) yield return null;
        }

        private IEnumerator SearchThenGather(int index)
        {
            CharacterMotor visitor = _visitors[index];
            yield return _search.Search(visitor, status => _statuses[index] = status);

            _statuses[index] = "Gather";
            yield return Walk(visitor, _readingSpots[index]);
            for (int i = 0; i < PiecesTotal; i++)
            {
                if (_search.Clues[i].Carrier == visitor) _search.Clues[i].LayDown(_paperSpots[i]);
            }

            _statuses[index] = "Wait";
            _visitorsGathered++;
        }

        private IEnumerator ReadPaper()
        {
            Beat = PaperStageBeat.Reading;
            SetAllStatuses("Read");
            Log("The paper is complete, the visitors read it");
            yield return StageWork.Do(_progress, ReadTask, _settings.ReadSeconds, _fearMeter, () => _lights.IsOn);
        }

        private IEnumerator PullLever()
        {
            Beat = PaperStageBeat.PullingLever;
            SetAllStatuses("Wait");
            CharacterMotor nearest = _visitors
                .OrderBy(visitor => Vector3.Distance(visitor.transform.position, _lever.PullSpot.position)).First();
            int index = Array.IndexOf(_visitors, nearest);

            Log($"{nearest.name} is nearest to the lever and goes to pull it");
            _statuses[index] = "To lever";
            yield return Walk(nearest, _lever.PullSpot);
            _statuses[index] = "Pull lever";
            yield return StageWork.Do(_progress, LeverTask, _settings.LeverSeconds, _fearMeter);

            _lever.Pull();
            Log("Lever pulled: 3Z is unlocked, step 2 is complete");
            EventBus.Publish(new StageCompleted(Step));
        }

        private IEnumerator Leave()
        {
            Beat = PaperStageBeat.Leaving;
            SetAllStatuses("Leave");
            for (int i = 0; i < _visitors.Length; i++) _visitors[i].WalkTo(_bathroomSpots[i].position);

            // Step 3 starts as soon as the first visitor is in First bathroom. The others keep walking.
            float deadline = Time.time + _settings.WalkTimeout;
            yield return null;
            while (!_visitors.Any(visitor => visitor.HasArrived) && Time.time < deadline) yield return null;

            Beat = PaperStageBeat.Finished;
            Log("The first visitor is in First bathroom. Step 3 starts");
            EventBus.Publish(new StageStarted(Step + 1));
        }

        private IEnumerator Walk(CharacterMotor visitor, Transform spot)
        {
            visitor.WalkTo(spot.position);
            return CharacterWalk.WaitForArrival(visitor, spot, _settings.WalkTimeout);
        }

        private void SetExitOpen(bool open)
        {
            foreach (CharacterMotor visitor in _visitors) visitor.SetAreaAllowed(_exitArea, open);
        }

        private void SetAllStatuses(string status) => Array.Fill(_statuses, status);

        private bool IsSetUp()
        {
            bool ready = _settings != null && _fearMeter != null && _lever != null && _lights != null
                && _search != null && _search.IsSetUp && _visitors.Length > 0
                && _readingSpots.Length >= _visitors.Length && _bathroomSpots.Length >= _visitors.Length
                && _paperSpots.Length >= PiecesTotal
                && _visitors.All(visitor => visitor != null);

            if (!ready)
                Debug.LogError("PaperStage: some Inspector fields are empty, or there are too few markers.", this);
            return ready;
        }

        private void Log(string message)
        {
            if (_logActions) Debug.Log($"[Step 2] {message}", this);
        }
    }
}
