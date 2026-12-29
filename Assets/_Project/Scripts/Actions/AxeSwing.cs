using System.Collections;
using BunkerMaster.Actors;
using BunkerMaster.Core;
using BunkerMaster.Rooms;
using UnityEngine;

namespace BunkerMaster.Actions
{
    /// <summary>
    /// Step 10, the actor's side: he chases the visitors, fetches an axe and swings it at them. If the GM cuts the
    /// lights during the swing, he slips out in the dark and seems to have vanished. If the chest is open before he
    /// starts to swing, he turns around. It runs by itself and costs no stamina.
    /// </summary>
    public class AxeSwing : MonoBehaviour
    {
        private const int Step = 10;
        private const float RaisedAngle = -20f;
        private const float StruckAngle = 80f;

        [SerializeField] private AxeSwingSettings _settings;
        [SerializeField] private Actor _actor;
        [SerializeField, Tooltip("First bathroom")] private RoomLights _lights;
        [SerializeField, Tooltip("What he carries during the chase")] private Transform _shovel;
        [SerializeField, Tooltip("Hidden until he picks it up. It swings around its local x axis")] private Transform _axe;

        [Header("Markers (the blue arrow is where he faces)")]
        [SerializeField, Tooltip("Where the chase ends")] private Transform _chaseSpot;
        [SerializeField, Tooltip("Where the axe is, in the GM room")] private Transform _axeSpot;
        [SerializeField, Tooltip("Where he swings the axe")] private Transform _swingSpot;
        [SerializeField, Tooltip("Out of the visitors' room")] private Transform _outsideSpot;

        private bool _isChestOpen;
        private bool _isAttacking;
        private float _swingEndsAt;

        public AxeSwingBeat Beat { get; private set; } = AxeSwingBeat.NotStarted;
        public float SwingSecondsLeft => Beat == AxeSwingBeat.Swinging ? Mathf.Max(0f, _swingEndsAt - Time.time) : 0f;
        public bool HasVanished { get; private set; }
        public Actor Actor => _actor;

        private void Awake()
        {
            if (_axe != null) _axe.gameObject.SetActive(false);
            if (_shovel != null) _shovel.gameObject.SetActive(true);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<StageStarted>(OnStageStarted);
            EventBus.Subscribe<StageCompleted>(OnStageCompleted);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<StageStarted>(OnStageStarted);
            EventBus.Unsubscribe<StageCompleted>(OnStageCompleted);
            // Disabling stops the coroutine, so the visitors must still hear that the attack is over.
            EndAttack();
        }

        private void OnStageStarted(StageStarted stage)
        {
            if (stage.Step != Step || Beat != AxeSwingBeat.NotStarted || !IsSetUp()) return;
            StartCoroutine(Run());
        }

        private void OnStageCompleted(StageCompleted stage)
        {
            if (stage.Step == Step) _isChestOpen = true;
        }

        private IEnumerator Run()
        {
            _actor.IsBusy = true;

            yield return ComeWithAxe();
            if (_isChestOpen) Log("The chest is already open, so he turns around");
            else yield return Swing();
            yield return Leave();
        }

        // Every part of this stops as soon as the chest is open.
        private IEnumerator ComeWithAxe()
        {
            Beat = AxeSwingBeat.Chasing;
            Log($"{_actor.name} chases the visitors");
            yield return Wait(_settings.HeadStartSeconds);
            if (_isChestOpen) yield break;
            _actor.Motor.RunTo(_chaseSpot.position);
            yield return Arrive(_chaseSpot, true, _settings.ChaseFearPerSecond);
            if (_isChestOpen) yield break;

            Beat = AxeSwingBeat.FetchingAxe;
            Log($"{_actor.name} leaves to fetch the axe");
            _actor.Motor.WalkTo(_axeSpot.position);
            yield return Arrive(_axeSpot, true);
            yield return Wait(_settings.PickUpSeconds);
            if (_isChestOpen) yield break;
            _shovel.gameObject.SetActive(false);
            _axe.gameObject.SetActive(true);

            Beat = AxeSwingBeat.ComingBack;
            Log($"{_actor.name} comes back with the axe");
            _actor.Motor.RunTo(_swingSpot.position);
            yield return Arrive(_swingSpot, true);
            while (!_lights.IsOn && !_isChestOpen) yield return null;
        }

        private IEnumerator Swing()
        {
            Beat = AxeSwingBeat.Swinging;
            _swingEndsAt = Time.time + _settings.SwingSeconds;
            _isAttacking = true;
            Log($"{_actor.name} swings the axe");
            EventBus.Publish(new AttackStarted(Step));
            EventBus.Publish(new ScareEvent(_actor.transform.position, _settings.SwingFear));

            Quaternion rest = _axe.localRotation;
            float startTime = Time.time;
            while (_lights.IsOn && Time.time < _swingEndsAt)
            {
                float swing = (1f - Mathf.Cos((Time.time - startTime) * _settings.SwingsPerSecond * 2f * Mathf.PI)) * 0.5f;
                _axe.localRotation = rest * Quaternion.Euler(Mathf.Lerp(RaisedAngle, StruckAngle, swing), 0f, 0f);
                yield return null;
            }

            _axe.localRotation = rest;
            bool wasCut = !_lights.IsOn;
            Beat = AxeSwingBeat.Leaving;

            if (wasCut)
            {
                Log($"The lights are cut, {_actor.name} slips out in the dark");
                _actor.Motor.RunTo(_outsideSpot.position);
                yield return Arrive(_outsideSpot, false);
                EndAttack();
                while (!_lights.IsOn) yield return null;
                HasVanished = true;
                Log("The lights are back and he has vanished");
                EventBus.Publish(new ScareEvent(_swingSpot.position, _settings.VanishFear));
            }
            else
            {
                Log($"{_actor.name} walks out in plain sight");
                EventBus.Publish(new ScareFlopped(Step));
                _actor.Motor.WalkTo(_outsideSpot.position);
                yield return Arrive(_outsideSpot, false);
                EndAttack();
            }
        }

        private IEnumerator Leave()
        {
            Beat = AxeSwingBeat.Leaving;
            _actor.Motor.WalkTo(_axeSpot.position);
            yield return Arrive(_axeSpot, false);
            _actor.IsBusy = false;
            Beat = AxeSwingBeat.Finished;
            Log($"{_actor.name} is done");
        }

        private void EndAttack()
        {
            if (!_isAttacking) return;
            _isAttacking = false;
            EventBus.Publish(new AttackEnded(Step));
        }

        private IEnumerator Wait(float seconds)
        {
            float endTime = Time.time + seconds;
            while (Time.time < endTime && !_isChestOpen) yield return null;
        }

        // Steps through the wait itself, so that it can be called off halfway.
        private IEnumerator Arrive(Transform spot, bool canBeCalledOff, float fearPerSecond = 0f)
        {
            IEnumerator arrival = CharacterWalk.WaitForArrival(_actor.Motor, spot, _settings.WalkTimeout);
            float nextScare = Time.time + 1f;
            while (!(canBeCalledOff && _isChestOpen) && arrival.MoveNext())
            {
                if (fearPerSecond > 0f && Time.time >= nextScare)
                {
                    EventBus.Publish(new ScareEvent(_actor.transform.position, fearPerSecond));
                    nextScare += 1f;
                }

                yield return arrival.Current;
            }
        }

        private bool IsSetUp()
        {
            bool ready = _settings != null && _actor != null && _lights != null && _shovel != null && _axe != null
                && _chaseSpot != null && _axeSpot != null && _swingSpot != null && _outsideSpot != null;

            if (!ready)
                Debug.LogError("AxeSwing: some Inspector fields are empty.", this);
            return ready;
        }

        private void Log(string message) => Debug.Log($"[Axe] {message}", this);
    }
}
