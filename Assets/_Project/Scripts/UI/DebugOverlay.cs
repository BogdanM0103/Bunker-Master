using System.Linq;
using BunkerMaster.Actions;
using BunkerMaster.Actors;
using BunkerMaster.Cameras;
using BunkerMaster.Core;
using BunkerMaster.Rooms;
using BunkerMaster.Story;
using BunkerMaster.Visitors;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BunkerMaster.UI
{
    /// <summary>Shows what the game is doing. Toggle with F1.</summary>
    public class DebugOverlay : MonoBehaviour
    {
        [Header("Leave empty whatever isn't in this scene")]
        [SerializeField] private OpeningSequence _opening;
        [SerializeField] private PaperStage _paperStage;
        [SerializeField] private BucketStage _bucketStage;
        [SerializeField] private MoveOnStage _moveStage;
        [SerializeField] private InfirmaryStage _infirmaryStage;
        [SerializeField] private MedsStage _medsStage;
        [SerializeField] private TagStage _tagStage;
        [SerializeField] private ChestStage _chestStage;
        [SerializeField] private VaultStage _vaultStage;
        [SerializeField] private AxeSwing _axeSwing;
        [SerializeField, Tooltip("One per chase step in this scene")] private ChaseStage[] _chaseStages;
        [SerializeField, Tooltip("Actors listed with their stamina. Empty = taken from the orders")] private Actor[] _shownActors;
        [SerializeField] private AlarmSiren _alarm;
        [SerializeField] private ActorsTakePlaces _places;
        [SerializeField] private DoorBang _doorBang;
        [SerializeField] private BucketHandoff _bucket;
        [SerializeField] private WheelchairPush _wheelchair;
        [SerializeField] private Ambush _ambush;
        [SerializeField] private ActorDispatch _dispatch;
        [SerializeField] private GameSession _session;
        [SerializeField] private CameraSwitcher _cameras;
        [SerializeField, Tooltip("Sandbox scenes only: shows how long until the step starts")] private StepStarter _starter;
        [SerializeField, Tooltip("The camera the visitor labels are drawn for if there is no CameraSwitcher. Empty = the main camera")] private Camera _labelCamera;
        [SerializeField] private VisitorFearMeter _fearMeter;
        [SerializeField] private bool _visible = true;

        private int _step = 1;
        private int _countdown;

        private void OnEnable()
        {
            EventBus.Subscribe<StageStarted>(OnStageStarted);
            EventBus.Subscribe<CountdownTicked>(OnCountdown);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<StageStarted>(OnStageStarted);
            EventBus.Unsubscribe<CountdownTicked>(OnCountdown);
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame) _visible = !_visible;
        }

        private void OnStageStarted(StageStarted stage) => _step = stage.Step;

        private void OnCountdown(CountdownTicked tick) => _countdown = tick.Number;

        private void OnGUI()
        {
            if (!_visible) return;

            GUILayout.BeginArea(new Rect(10f, 10f, 360f, 480f));
            GUILayout.BeginVertical(GUI.skin.box);
            DrawCurrentStep();
            if (_countdown > 0) GUILayout.Label($"Countdown: {_countdown}");
            if (_fearMeter != null)
                GUILayout.Label($"Visitor fear {_fearMeter.Value:0} · {_fearMeter.State} · fill ×{FearModel.SearchEfficiency(_fearMeter.Value):0.00}");
            if (_session != null && _session.Timer != null)
                GUILayout.Label($"Time left {(int)_session.Timer.Remaining / 60}:{(int)_session.Timer.Remaining % 60:00}");
            DrawActors();
            DrawOrders();
            GUILayout.EndVertical();
            GUILayout.EndArea();

            if (_step == 2 && _paperStage != null) DrawVisitorStatuses(_paperStage);
            else if (_step == 3 && _bucketStage != null) DrawVisitorStatuses(_bucketStage);
            else if (_moveStage != null && _step == _moveStage.Step) DrawVisitorStatuses(_moveStage);
            else if (_step == 5 && _infirmaryStage != null) DrawVisitorStatuses(_infirmaryStage);
            else if (_step == 6 && _medsStage != null) DrawVisitorStatuses(_medsStage);
            else if (_step == 7 && _tagStage != null) DrawVisitorStatuses(_tagStage);
            else if (_step == 10 && _chestStage != null) DrawVisitorStatuses(_chestStage);
            else if (_step == 11 && _vaultStage != null) DrawVisitorStatuses(_vaultStage);
            else
            {
                ChaseStage chase = CurrentChase();
                if (chase != null) DrawVisitorStatuses(chase);
            }
        }

        private ChaseStage CurrentChase() => _chaseStages?.FirstOrDefault(chase => chase != null && chase.Step == _step);

        private void DrawCurrentStep()
        {
            ChaseStage chase = CurrentChase();
            if (_starter != null && _starter.SecondsLeft > 0f)
                GUILayout.Label($"Step {_starter.Step} starts in {Mathf.CeilToInt(_starter.SecondsLeft)} s. The visitors wait until then");
            else if (_step == 1 && _opening != null) GUILayout.Label($"Step 1: {_opening.Beat}");
            else if (_step == 2 && _paperStage != null) DrawPaperStage();
            else if (_step == 3 && _bucketStage != null) DrawBucketStage();
            else if (_moveStage != null && _step == _moveStage.Step) GUILayout.Label($"Step {_step}: {_moveStage.Description}");
            else if (_step == 5 && _infirmaryStage != null) GUILayout.Label($"Step 5: {_infirmaryStage.Beat}");
            else if (_step == 6 && _medsStage != null) DrawMedsStage();
            else if (_step == 7 && _tagStage != null) DrawTagStage();
            else if (_step == 10 && _chestStage != null) DrawChestStage();
            else if (_step == 11 && _vaultStage != null) DrawVaultStage();
            else if (chase != null) GUILayout.Label($"Step {_step}: {chase.Beat} · {chase.Description}");
            else GUILayout.Label($"Step {_step}: not in this scene yet");
        }

        private void DrawPaperStage()
        {
            GUILayout.Label($"Step 2: {_paperStage.Beat} · pieces {_paperStage.PiecesFound}/{_paperStage.PiecesTotal}");
            DrawProgress(_paperStage.Progress);
        }

        private void DrawBucketStage()
        {
            GUILayout.Label($"Step 3: {_bucketStage.Beat}");
            DrawProgress(_bucketStage.Progress);
        }

        private void DrawMedsStage()
        {
            GUILayout.Label($"Step 6: {_medsStage.Beat} · pieces {_medsStage.PiecesFound}/{_medsStage.PiecesTotal}");
            DrawProgress(_medsStage.Progress);
        }

        private void DrawTagStage()
        {
            GUILayout.Label($"Step 7: {_tagStage.Beat}");
            DrawProgress(_tagStage.Progress);
        }

        private void DrawChestStage()
        {
            GUILayout.Label($"Step 10: {_chestStage.Beat}");
            DrawProgress(_chestStage.Progress);
        }

        private void DrawVaultStage()
        {
            GUILayout.Label($"Step 11: {_vaultStage.Beat}");
            DrawProgress(_vaultStage.Progress);
        }

        private static void DrawProgress(float progress)
        {
            GUILayout.Label($"Progress {progress * 100f:0}%");
            GUILayout.HorizontalSlider(progress, 0f, 1f);
        }

        private void DrawActors()
        {
            Actor[] actors = _shownActors != null && _shownActors.Length > 0 ? _shownActors : _doorBang != null ? _doorBang.Actors : _bucket != null ? _bucket.Actors : _wheelchair != null ? _wheelchair.Actors : _places != null ? _places.Actors : null;
            if (actors == null) return;
            foreach (Actor actor in actors)
                GUILayout.Label($"{actor.name}: stamina {actor.Stamina.Value:0}{StatusOf(actor)}");
        }

        private static string StatusOf(Actor actor)
        {
            if (actor.IsBusy) return " · busy";
            if (actor.Post == null) return "";
            return $" · {(actor.Motor.HasArrived ? "in" : "walking to")} {actor.Post.DisplayName}";
        }

        private void DrawOrders()
        {
            if (_dispatch != null)
            {
                GUILayout.Label($"D: send an actor to {_dispatch.DarkZone.DisplayName}{NotNow(_dispatch.CanSend(_dispatch.DarkZone))}");
                GUILayout.Label($"I: send an actor to {_dispatch.Infirmary.DisplayName}{NotNow(_dispatch.CanSend(_dispatch.Infirmary))}");
            }

            if (_doorBang != null) GUILayout.Label($"B: bang on the door{NotNow(_doorBang.CanOrder)}");
            if (_bucket != null)
            {
                GUILayout.Label($"N: send the bucket actor{NotNow(_bucket.CanSend)} · {_bucket.State}");
                GUILayout.Label($"K: lower the bucket{NotNow(_bucket.CanLower)}");
            }

            if (_wheelchair != null) GUILayout.Label($"W: push the wheelchair{WheelchairStatus()}");
            if (_alarm != null) GUILayout.Label($"A: sound the alarm{AlarmStatus()}");
            if (_ambush != null) GUILayout.Label($"J: order the ambush{AmbushStatus()}");
            if (_axeSwing != null) GUILayout.Label(AxeStatus());
            ChaseStage chase = CurrentChase();
            if (chase != null && chase.CanOrderJumpOut)
                GUILayout.Label($"H: order the jump-out · {Mathf.CeilToInt(chase.JumpOutSecondsLeft)} s left");

            GUILayout.Label(_cameras != null ? "L: cut the lights on screen · C: next camera" : "L: cut the lights");
        }

        private string WheelchairStatus()
        {
            if (_wheelchair.HasBeenOrdered) return " (done)";
            if (!_wheelchair.CanOrder) return " (not now)";
            return _infirmaryStage != null ? $" · {Mathf.CeilToInt(_infirmaryStage.MiddleSecondsLeft)} s left" : "";
        }

        private string AlarmStatus()
        {
            if (_alarm.HasSounded) return " (done)";
            if (!_alarm.CanSound) return " (not now)";
            return _medsStage != null ? $" · {Mathf.CeilToInt(_medsStage.AlarmSecondsLeft)} s left" : "";
        }

        private string AmbushStatus()
        {
            if (_ambush.HasBeenOrdered) return " (done)";
            if (!_ambush.CanOrder) return " (not now)";
            ChaseStage chase = CurrentChase();
            return chase != null ? $" · {Mathf.CeilToInt(chase.PauseSecondsLeft)} s left" : "";
        }

        private string AxeStatus()
        {
            if (_axeSwing.Beat == AxeSwingBeat.Swinging)
                return $"Axe: cut the lights now · {Mathf.CeilToInt(_axeSwing.SwingSecondsLeft)} s left";
            return $"Axe: {_axeSwing.Beat}{(_axeSwing.HasVanished ? " · vanished" : "")}";
        }

        private static string NotNow(bool isPossible) => isPossible ? "" : " (not now)";

        private void DrawVisitorStatuses(IVisitorStatuses step)
        {
            Camera view = _cameras != null ? _cameras.Current : _labelCamera != null ? _labelCamera : Camera.main;
            if (view == null) return;

            for (int i = 0; i < step.Visitors.Count; i++)
            {
                Vector3 point = view.WorldToScreenPoint(step.Visitors[i].transform.position + Vector3.up * 2f);
                if (point.z > 0f)
                    GUI.Label(new Rect(point.x - 20f, Screen.height - point.y - 20f, 200f, 22f), step.StatusOf(i));
            }
        }
    }
}
