using System;
using System.Collections;
using BunkerMaster.Core;
using BunkerMaster.Rooms;
using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>
    /// Step 1, the automatic opening: entry, line-up, countdown, strobe scare, closet exit.
    /// Ends by publishing StageStarted(2).
    /// </summary>
    public class OpeningSequence : MonoBehaviour
    {
        [SerializeField] private OpeningSettings _settings;
        [SerializeField] private bool _playOnStart = true;
        [SerializeField, Tooltip("Writes every action to the Console")] private bool _logActions = true;

        [Header("Characters")]
        [SerializeField, Tooltip("In walking order: the first one leads")] private CharacterMotor[] _visitors;
        [SerializeField, Tooltip("The actor the GM picked. Set by hand until the selection UI exists")] private CharacterMotor _actor;
        [SerializeField, Tooltip("Blindfold objects, hidden at zero")] private GameObject[] _blindfolds;

        [Header("Room")]
        [SerializeField] private LockedDoor _corridorDoor;
        [SerializeField] private LockedDoor _closetDoor;
        [SerializeField] private RoomLights _lights;

        [Header("Markers (the blue arrow is where the character faces)")]
        [SerializeField, Tooltip("One per visitor, along the bottom wall. The first visitor takes the first spot")] private Transform[] _lineUpSpots;
        [SerializeField, Tooltip("Just inside the Corridor door")] private Transform _actorEntrySpot;
        [SerializeField] private Transform _closetFrontSpot;
        [SerializeField] private Transform _closetInsideSpot;
        [SerializeField, Tooltip("Where the actor runs to, right in front of the visitors")] private Transform _scareSpot;
        [SerializeField] private Transform _gmRoomSpot;

        [Header("Speaker")]
        [SerializeField] private AudioSource _speaker;
        [SerializeField, Tooltip("Optional voice clips: 5, 4, 3, 2, 1")] private AudioClip[] _countdownClips;

        public OpeningBeat Beat { get; private set; } = OpeningBeat.NotStarted;

        private void Start()
        {
            if (_playOnStart) Play();
        }

        public void Play()
        {
            if (Beat != OpeningBeat.NotStarted || !IsSetUp()) return;
            StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            yield return Enter();
            yield return LineUp();
            yield return CountDown();
            yield return Scare();
            yield return Exit();

            Beat = OpeningBeat.Finished;
            Log("Finished. Step 2 starts");
            EventBus.Publish(new StageStarted(2));

            yield return ReturnToGMRoom();
        }

        private IEnumerator Enter()
        {
            Beat = OpeningBeat.Entry;
            Log($"Entry: {_visitors.Length} visitors walk in, {_actor.name} follows");
            _lights.TurnOn();
            _corridorDoor.TryOpen();
            yield return WaitForDoorway();

            for (int i = 0; i < _visitors.Length; i++)
            {
                _visitors[i].WalkTo(_lineUpSpots[i].position);
                yield return new WaitForSeconds(_settings.VisitorSpacing);
            }

            _actor.WalkTo(_actorEntrySpot.position);
            for (int i = 0; i < _visitors.Length; i++)
                yield return WaitForArrival(_visitors[i], _lineUpSpots[i]);
            yield return WaitForArrival(_actor, _actorEntrySpot);

            _corridorDoor.CloseAndLock();
            Log("Corridor door closed and locked");
        }

        private IEnumerator LineUp()
        {
            Beat = OpeningBeat.LineUp;
            Log($"Line-up: visitors are at the wall, {_actor.name} walks to the closet");
            _actor.WalkTo(_closetFrontSpot.position);
            yield return WaitForArrival(_actor, _closetFrontSpot);
            Log($"{_actor.name} stands in the room, in front of the closet");
            yield return new WaitForSeconds(_settings.LineUpHold);
        }

        private IEnumerator CountDown()
        {
            Beat = OpeningBeat.Countdown;
            Log("Lights off, countdown starts");
            _lights.TurnOff();

            for (int number = _settings.CountdownFrom; number > 0; number--)
            {
                Log($"Speaker: {number}");
                EventBus.Publish(new CountdownTicked(number));
                PlayCountdownClip(_settings.CountdownFrom - number);
                yield return new WaitForSeconds(_settings.CountdownInterval);
            }

            EventBus.Publish(new CountdownTicked(0));
        }

        private IEnumerator Scare()
        {
            Beat = OpeningBeat.Scare;
            Log($"Zero: blindfolds off, strobe on, {_actor.name} runs at the visitors");
            foreach (GameObject blindfold in _blindfolds)
                if (blindfold != null) blindfold.SetActive(false);

            _lights.StartStrobe(_settings.StrobeRate, _settings.SoftStrobe);
            _actor.RunTo(_scareSpot.position);

            // The scare lands when he reaches them, or when the strobe ends if he is too slow.
            float strobeEnd = Time.time + _settings.StrobeDuration;
            yield return null;
            while (Time.time < strobeEnd && !_actor.HasArrived) yield return null;
            Log($"{_actor.name} scares the visitors");
            EventBus.Publish(new ScareEvent(_actor.transform.position, _settings.ScareStrength));
            while (Time.time < strobeEnd) yield return null;
        }

        private IEnumerator Exit()
        {
            Beat = OpeningBeat.Exit;
            Log($"Strobe off, dark: {_actor.name} runs to the closet");
            _lights.TurnOff();
            _closetDoor.TryOpen();

            yield return WaitForDoorway();
            _actor.RunTo(_closetInsideSpot.position);
            yield return WaitForArrival(_actor, _closetInsideSpot);

            _closetDoor.Close();
            while (_closetDoor.IsMoving) yield return null;

            Log($"{_actor.name} is gone: closet shut in the dark, lights on");
            _lights.TurnOn();
        }

        // The hidden passage isn't modelled yet, so he disappears and comes back later.
        private IEnumerator ReturnToGMRoom()
        {
            _actor.gameObject.SetActive(false);
            yield return new WaitForSeconds(_settings.PassageDuration);
            _actor.transform.position = _gmRoomSpot.position;
            _actor.gameObject.SetActive(true);
            _actor.Teleport(_gmRoomSpot.position);
            Log($"{_actor.name} is back in the GM room");
        }

        // An opened door takes a moment to reappear in the NavMesh. Paths planned sooner stop at the doorway.
        private static IEnumerator WaitForDoorway()
        {
            yield return new WaitForSeconds(0.2f);
        }

        private IEnumerator WaitForArrival(CharacterMotor character, Transform spot)
        {
            float deadline = Time.time + _settings.WalkTimeout;
            yield return null;
            while (!character.HasArrived && Time.time < deadline) yield return null;

            // HasArrived is also true at the end of a blocked path, so check the real distance.
            Vector3 offset = character.transform.position - spot.position;
            offset.y = 0f;
            if (offset.magnitude > 1f)
            {
                Debug.LogWarning($"{character.name} could not reach {spot.name}, so it was moved there. Check the NavMesh.", spot);
                character.Teleport(spot.position);
            }

            character.Face(spot.rotation);
        }

        private void Log(string message)
        {
            if (_logActions) Debug.Log($"[Step 1] {message}", this);
        }

        private void PlayCountdownClip(int index)
        {
            if (_speaker != null && index < _countdownClips.Length && _countdownClips[index] != null)
                _speaker.PlayOneShot(_countdownClips[index]);
        }

        private bool IsSetUp()
        {
            bool ready = _settings != null && _actor != null && _corridorDoor != null && _closetDoor != null
                && _lights != null && _actorEntrySpot != null && _closetFrontSpot != null
                && _closetInsideSpot != null && _scareSpot != null && _gmRoomSpot != null
                && _visitors.Length > 0 && _lineUpSpots.Length >= _visitors.Length
                && Array.TrueForAll(_visitors, visitor => visitor != null)
                && Array.TrueForAll(_lineUpSpots, spot => spot != null);

            if (!ready)
                Debug.LogError("OpeningSequence: some Inspector fields are empty, or there are fewer line-up spots than visitors.", this);
            return ready;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            if (_lineUpSpots != null)
                foreach (Transform spot in _lineUpSpots) DrawSpot(spot);

            Gizmos.color = Color.red;
            DrawSpot(_actorEntrySpot);
            DrawSpot(_closetFrontSpot);
            DrawSpot(_closetInsideSpot);
            DrawSpot(_scareSpot);
            DrawSpot(_gmRoomSpot);
        }

        private static void DrawSpot(Transform spot)
        {
            if (spot == null) return;
            Gizmos.DrawWireSphere(spot.position, 0.25f);
            Gizmos.DrawRay(spot.position, spot.forward * 0.6f);
        }
    }
}
