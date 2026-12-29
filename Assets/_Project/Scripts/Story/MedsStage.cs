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
    /// Step 6: the visitors find the paper pieces in the Infirmary, read the paper, put the meds on the hospital
    /// table, wait at 3Z for the alarm and run to Second bathroom.
    /// Starts on StageStarted(6) and ends by publishing StageStarted(7).
    /// </summary>
    public class MedsStage : MonoBehaviour, IVisitorStatuses
    {
        private const int Step = 6;

        [SerializeField] private MedsStageSettings _settings;
        [SerializeField] private VisitorFearMeter _fearMeter;
        [SerializeField, Tooltip("Writes every action to the Console")] private bool _logActions = true;

        [Header("Room")]
        [SerializeField] private CharacterMotor[] _visitors;
        [SerializeField] private PaperSearch _search;
        [SerializeField] private KeyItem _meds;
        [SerializeField] private AlarmSiren _alarm;
        [SerializeField] private RoomLights _lights;
        [SerializeField, Tooltip("NavMesh areas on the ways out. Closed to the visitors from the start of the step until the alarm")]
        private string[] _exitAreas = { "ActorFrontWay", "InfirmaryExit" };

        [Header("Markers (the blue arrow is where the character faces)")]
        [SerializeField, Tooltip("Where a visitor stands to find the meds")] private Transform _medsSpot;
        [SerializeField, Tooltip("Where he stands at the hospital table")] private Transform _tableSpot;
        [SerializeField, Tooltip("On the hospital table, where the meds are put")] private Transform _tableTop;
        [SerializeField, Tooltip("Around the paper, one per visitor")] private Transform[] _readingSpots;
        [SerializeField, Tooltip("On the floor in the light, one per paper piece")] private Transform[] _paperSpots;
        [SerializeField, Tooltip("At the 3Z door, one per visitor")] private Transform[] _doorSpots;
        [SerializeField, Tooltip("In Second bathroom, one per visitor")] private Transform[] _bathroomSpots;

        private StageProgress _progress;
        private string[] _statuses = Array.Empty<string>();
        private int _visitorsGathered;
        private float _autoAlarmTime;

        // The bar's tasks are the pieces first, then reading, finding the meds and placing them.
        private int ReadTask => PiecesTotal;
        private int FindMedsTask => PiecesTotal + 1;
        private int PlaceMedsTask => PiecesTotal + 2;

        public MedsStageBeat Beat { get; private set; } = MedsStageBeat.NotStarted;
        public float Progress => _progress?.Value ?? 0f;
        public int PiecesFound => _search.PiecesFound;
        public int PiecesTotal => _search.Clues.Count;
        public IReadOnlyList<CharacterMotor> Visitors => _visitors;

        /// <summary>Seconds until the alarm sounds by itself, 0 outside that moment.</summary>
        public float AlarmSecondsLeft => Beat == MedsStageBeat.WaitingForAlarm ? Mathf.Max(0f, _autoAlarmTime - Time.time) : 0f;

        public string StatusOf(int visitor) => visitor < _statuses.Length ? _statuses[visitor] : "";

        private void OnEnable() => EventBus.Subscribe<StageStarted>(OnStageStarted);

        private void OnDisable() => EventBus.Unsubscribe<StageStarted>(OnStageStarted);

        private void OnStageStarted(StageStarted stage)
        {
            if (stage.Step != Step || Beat != MedsStageBeat.NotStarted || !IsSetUp()) return;
            StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            _statuses = new string[_visitors.Length];
            _progress = new StageProgress(_search.Clues.Select(_ => _settings.PieceShare)
                .Append(_settings.ReadShare).Append(_settings.FindMedsShare).Append(_settings.PlaceMedsShare).ToArray());

            // Not in Start(): the visitors must be able to walk in at step 5.
            SetExitsOpen(false);

            yield return FindPieces();
            yield return ReadPaper();
            yield return PlaceMeds();
            yield return WaitForAlarm();
            yield return Retreat();
        }

        private IEnumerator FindPieces()
        {
            Beat = MedsStageBeat.Searching;
            Log("The visitors spread out and search");

            _search.Begin(_progress);
            for (int i = 0; i < _visitors.Length; i++) StartCoroutine(SearchThenGather(i));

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
            Beat = MedsStageBeat.Reading;
            SetAllStatuses("Read");
            Log("The paper is complete, the visitors read it");
            yield return StageWork.Do(_progress, ReadTask, _settings.ReadSeconds, _fearMeter, () => _lights.IsOn);
        }

        private IEnumerator PlaceMeds()
        {
            Beat = MedsStageBeat.PlacingMeds;
            CharacterMotor nearest = _visitors
                .OrderBy(visitor => Vector3.Distance(visitor.transform.position, _medsSpot.position)).First();
            int carrier = Array.IndexOf(_visitors, nearest);
            Log($"{nearest.name} is nearest to the meds and goes for them, the others go to 3Z");

            var others = new List<Coroutine>();
            for (int i = 0; i < _visitors.Length; i++)
            {
                if (i != carrier) others.Add(StartCoroutine(GoToDoor(i)));
            }

            _statuses[carrier] = "To meds";
            yield return Walk(nearest, _medsSpot);
            _statuses[carrier] = "Find meds";
            yield return StageWork.Do(_progress, FindMedsTask, _settings.FindMedsSeconds, _fearMeter);
            _meds.GiveTo(nearest);

            _statuses[carrier] = "To table";
            yield return Walk(nearest, _tableSpot);
            _statuses[carrier] = "Place meds";
            yield return StageWork.Do(_progress, PlaceMedsTask, _settings.PlaceMedsSeconds, _fearMeter);
            _meds.Drop(_tableTop.position);
            Log("The meds are on the hospital table");

            yield return GoToDoor(carrier);
            foreach (Coroutine walk in others) yield return walk;
        }

        private IEnumerator GoToDoor(int index)
        {
            _statuses[index] = "To 3Z";
            yield return Walk(_visitors[index], _doorSpots[index]);
            _statuses[index] = "Wait";
        }

        private IEnumerator WaitForAlarm()
        {
            Beat = MedsStageBeat.WaitingForAlarm;
            _autoAlarmTime = Time.time + _settings.AutoAlarmSeconds;
            _alarm.Arm();
            Log("The visitors wait at 3Z for the alarm");

            while (!_alarm.HasSounded)
            {
                if (Time.time >= _autoAlarmTime) _alarm.Sound();
                yield return null;
            }
        }

        private IEnumerator Retreat()
        {
            Beat = MedsStageBeat.Retreating;
            SetExitsOpen(true);
            Log("The visitors run to Second bathroom");

            Coroutine[] runs = _visitors.Select((visitor, i) => StartCoroutine(RunToBathroom(i))).ToArray();
            foreach (Coroutine run in runs) yield return run;

            Beat = MedsStageBeat.Finished;
            SetAllStatuses("");
            Log("Everyone is in Second bathroom: step 6 is complete");
            EventBus.Publish(new StageCompleted(Step));
            EventBus.Publish(new StageStarted(Step + 1));
        }

        private IEnumerator RunToBathroom(int index)
        {
            _statuses[index] = "Run";
            _visitors[index].RunTo(_bathroomSpots[index].position);
            yield return CharacterWalk.WaitForArrival(_visitors[index], _bathroomSpots[index], _settings.WalkTimeout);
            _statuses[index] = "Wait";
        }

        private IEnumerator Walk(CharacterMotor visitor, Transform spot)
        {
            visitor.WalkTo(spot.position);
            return CharacterWalk.WaitForArrival(visitor, spot, _settings.WalkTimeout);
        }

        private void SetExitsOpen(bool open)
        {
            foreach (CharacterMotor visitor in _visitors)
            {
                foreach (string area in _exitAreas) visitor.SetAreaAllowed(area, open);
            }
        }

        private void SetAllStatuses(string status) => Array.Fill(_statuses, status);

        private bool IsSetUp()
        {
            bool ready = _settings != null && _fearMeter != null && _meds != null && _alarm != null && _lights != null
                && _medsSpot != null && _tableSpot != null && _tableTop != null
                && _search != null && _search.IsSetUp && _visitors.Length > 0
                && _readingSpots.Length >= _visitors.Length && _doorSpots.Length >= _visitors.Length
                && _bathroomSpots.Length >= _visitors.Length && _paperSpots.Length >= PiecesTotal
                && _visitors.All(visitor => visitor != null);

            if (!ready)
                Debug.LogError("MedsStage: some Inspector fields are empty, or there are too few markers.", this);
            return ready;
        }

        private void Log(string message)
        {
            if (_logActions) Debug.Log($"[Step 6] {message}", this);
        }
    }
}
