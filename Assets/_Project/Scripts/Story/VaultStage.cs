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
    /// Step 11: back in Starting room the visitors open the vault, read the paper inside
    /// and set the wall clock to the hour it names.
    /// Starts on StageStarted(11) and ends by publishing StageStarted(12).
    /// </summary>
    public class VaultStage : MonoBehaviour, IVisitorStatuses
    {
        private const int Step = 11;

        // The bar's tasks, in the order of their shares.
        private const int VaultTask = 0;
        private const int ReadTask = 1;
        private const int ClockTask = 2;

        [SerializeField] private VaultStageSettings _settings;
        [SerializeField] private VisitorFearMeter _fearMeter;
        [SerializeField, Tooltip("Writes every action to the Console")] private bool _logActions = true;
        [SerializeField] private CharacterMotor[] _visitors;
        [SerializeField, Tooltip("The vault key from the chest. If nobody carries it, the nearest visitor gets it")] private KeyItem _key;
        [SerializeField] private ItemBox _vault;
        [SerializeField] private AnalogClock _clock;
        [SerializeField, Tooltip("Starting room")] private RoomLights _lights;
        [SerializeField, Tooltip("Where the paper is read, one per visitor")] private Transform[] _readingSpots;

        private StageProgress _progress;
        private string[] _statuses = Array.Empty<string>();

        public VaultStageBeat Beat { get; private set; } = VaultStageBeat.NotStarted;
        public float Progress => _progress?.Value ?? 0f;
        public IReadOnlyList<CharacterMotor> Visitors => _visitors;

        public string StatusOf(int visitor) => visitor < _statuses.Length ? _statuses[visitor] : "";

        private void OnEnable() => EventBus.Subscribe<StageStarted>(OnStageStarted);

        private void OnDisable() => EventBus.Unsubscribe<StageStarted>(OnStageStarted);

        private void OnStageStarted(StageStarted stage)
        {
            if (stage.Step != Step || Beat != VaultStageBeat.NotStarted || !IsSetUp()) return;
            StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            _statuses = new string[_visitors.Length];
            _progress = new StageProgress(_settings.VaultShare, _settings.ReadShare, _settings.ClockShare);

            yield return OpenVault();
            yield return ReadPaper();
            yield return SetClock();
        }

        private IEnumerator OpenVault()
        {
            Beat = VaultStageBeat.ToVault;

            int carrier = Array.IndexOf(_visitors, _key.Carrier);
            if (carrier < 0)
            {
                carrier = Nearest(_key.transform);
                _key.GiveTo(_visitors[carrier]);
            }

            Log($"{_visitors[carrier].name} takes the key to the vault");

            var walks = new List<Coroutine>();
            for (int i = 0; i < _visitors.Length; i++)
                walks.Add(StartCoroutine(i == carrier ? UseKey(i) : Gather(i)));

            foreach (Coroutine walk in walks) yield return walk;
        }

        private IEnumerator UseKey(int index)
        {
            CharacterMotor visitor = _visitors[index];
            _statuses[index] = "To vault";
            yield return Walk(visitor, _vault.UseSpot);

            Beat = VaultStageBeat.OpeningVault;
            _statuses[index] = "Open vault";
            yield return StageWork.Do(_progress, VaultTask, _settings.OpenVaultSeconds, _fearMeter, CanWork);

            _key.gameObject.SetActive(false);
            _vault.Open();
            Log("The vault is open");
            yield return new WaitForSeconds(_vault.OpenSeconds);

            if (_vault.Content != null)
            {
                _vault.Content.GiveTo(visitor);
                Log($"{visitor.name} takes the {_vault.Content.name}");
            }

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
            Beat = VaultStageBeat.Reading;
            SetAllStatuses("Read");
            Log("The visitors read the paper");
            yield return StageWork.Do(_progress, ReadTask, _settings.ReadSeconds, _fearMeter, CanWork);
            Log($"The paper says to set the clock to {_clock.TargetLabel}");
        }

        private IEnumerator SetClock()
        {
            Beat = VaultStageBeat.SettingClock;
            SetAllStatuses("Wait");

            int setter = Nearest(_clock.UseSpot);
            Log($"{_visitors[setter].name} goes to the clock");
            _statuses[setter] = "To clock";
            yield return Walk(_visitors[setter], _clock.UseSpot);

            _statuses[setter] = "Set clock";
            // Steps through the work itself, so the hands follow it and stop when it pauses.
            IEnumerator work = StageWork.Do(_progress, ClockTask, _settings.SetClockSeconds, _fearMeter, CanWork);
            while (work.MoveNext())
            {
                _clock.ShowProgress(_progress.TaskProgress(ClockTask));
                yield return work.Current;
            }

            _clock.ShowProgress(1f);

            Beat = VaultStageBeat.Finished;
            SetAllStatuses("");
            Log($"The clock shows {_clock.TargetLabel}: step 11 is complete");
            EventBus.Publish(new StageCompleted(Step));
            EventBus.Publish(new StageStarted(Step + 1));
        }

        private bool CanWork() => _lights.IsOn;

        private int Nearest(Transform spot) =>
            Enumerable.Range(0, _visitors.Length)
                .OrderBy(i => Vector3.Distance(_visitors[i].transform.position, spot.position))
                .First();

        private IEnumerator Walk(CharacterMotor visitor, Transform spot)
        {
            visitor.WalkTo(spot.position);
            return CharacterWalk.WaitForArrival(visitor, spot, _settings.WalkTimeout);
        }

        private void SetAllStatuses(string status) => Array.Fill(_statuses, status);

        private bool IsSetUp()
        {
            bool ready = _settings != null && _fearMeter != null && _key != null && _lights != null
                && _vault != null && _vault.UseSpot != null
                && _clock != null && _clock.UseSpot != null
                && _visitors.Length > 0 && _visitors.All(visitor => visitor != null)
                && _readingSpots.Length >= _visitors.Length && _readingSpots.Take(_visitors.Length).All(spot => spot != null);

            if (!ready)
                Debug.LogError("VaultStage: some Inspector fields are empty, or there are too few markers.", this);
            return ready;
        }

        private void Log(string message)
        {
            if (_logActions) Debug.Log($"[Step 11] {message}", this);
        }
    }
}
