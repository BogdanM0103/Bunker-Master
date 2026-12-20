using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BunkerMaster.Core;
using BunkerMaster.Rooms;
using BunkerMaster.Visitors;
using UnityEngine;
using Random = UnityEngine.Random;

namespace BunkerMaster.Story
{
    /// <summary>
    /// How visitors search a room for paper pieces: each wanders in random directions, and at every stop
    /// may go straight to a hiding place instead. The more scared they are, the less often that happens.
    /// </summary>
    public class PaperSearch : MonoBehaviour
    {
        [SerializeField] private PaperSearchSettings _settings;
        [SerializeField] private VisitorFearMeter _fearMeter;
        [SerializeField, Tooltip("The hiding places with the paper pieces")] private ClueItem[] _clues;
        [SerializeField, Tooltip("Writes every find to the Console")] private bool _logActions = true;

        private readonly List<ClueItem> _unclaimed = new();
        private StageProgress _progress;

        public IReadOnlyList<ClueItem> Clues => _clues;
        public int PiecesFound { get; private set; }
        public bool AllFound => PiecesFound >= _clues.Length;
        public bool IsSetUp => _settings != null && _fearMeter != null
            && _clues.Length > 0 && _clues.All(clue => clue != null);

        /// <summary>Call once before the visitors search. The pieces must be the first tasks of the bar.</summary>
        public void Begin(StageProgress progress)
        {
            _progress = progress;
            PiecesFound = 0;
            _unclaimed.Clear();
            _unclaimed.AddRange(_clues);
        }

        /// <summary>One visitor's search. Ends when all pieces are found, by anyone.</summary>
        public IEnumerator Search(CharacterMotor visitor, Action<string> setStatus)
        {
            while (!AllFound)
            {
                float chance = FearModel.ClueChance(_fearMeter.Value, _settings.CalmClueChance);
                if (_unclaimed.Count > 0 && Random.value < chance)
                    yield return SearchHidingPlace(visitor, setStatus);
                else
                    yield return Wander(visitor, setStatus);
            }
        }

        private IEnumerator SearchHidingPlace(CharacterMotor visitor, Action<string> setStatus)
        {
            // Claimed at once, so two visitors never search the same place.
            ClueItem clue = _unclaimed[Random.Range(0, _unclaimed.Count)];
            _unclaimed.Remove(clue);

            setStatus("To clue");
            visitor.WalkTo(clue.SearchSpot.position);
            yield return CharacterWalk.WaitForArrival(visitor, clue.SearchSpot, _settings.WalkTimeout);

            setStatus("Search");
            yield return StageWork.Do(_progress, Array.IndexOf(_clues, clue), _settings.SearchSeconds, _fearMeter);

            clue.GiveTo(visitor);
            PiecesFound++;
            if (_logActions)
                Debug.Log($"[Search] {visitor.name} found a piece in {clue.name} ({PiecesFound}/{_clues.Length})", this);
            EventBus.Publish(new ClueFound(PiecesFound, _clues.Length));
        }

        private IEnumerator Wander(CharacterMotor visitor, Action<string> setStatus)
        {
            setStatus("Wander");
            visitor.WalkTo(visitor.RandomPointAround(_settings.MinWander, _settings.MaxWander));
            float walkDeadline = Time.time + _settings.WalkTimeout;
            yield return null;
            while (!visitor.HasArrived && !AllFound && Time.time < walkDeadline) yield return null;

            setStatus("Look");
            float lookDeadline = Time.time + _settings.LookSeconds;
            while (!AllFound && Time.time < lookDeadline) yield return null;
        }
    }
}
