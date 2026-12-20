using BunkerMaster.Actions;
using BunkerMaster.Actors;
using BunkerMaster.Core;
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
        [SerializeField] private DoorBang _doorBang;
        [SerializeField] private GameSession _session;
        [SerializeField, Tooltip("The camera the visitor labels are drawn for. Empty = the main camera")] private Camera _labelCamera;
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

            GUILayout.BeginArea(new Rect(10f, 10f, 360f, 300f));
            GUILayout.BeginVertical(GUI.skin.box);
            DrawCurrentStep();
            if (_countdown > 0) GUILayout.Label($"Countdown: {_countdown}");
            if (_fearMeter != null)
                GUILayout.Label($"Visitor fear {_fearMeter.Value:0} · {_fearMeter.State} · fill ×{FearModel.SearchEfficiency(_fearMeter.Value):0.00}");
            if (_session != null && _session.Timer != null)
                GUILayout.Label($"Time left {(int)_session.Timer.Remaining / 60}:{(int)_session.Timer.Remaining % 60:00}");
            if (_doorBang != null) DrawDoorBang();
            GUILayout.EndVertical();
            GUILayout.EndArea();

            if (_paperStage != null) DrawVisitorStatuses();
        }

        private void DrawCurrentStep()
        {
            if (_step == 1 && _opening != null) GUILayout.Label($"Step 1: {_opening.Beat}");
            else if (_step == 2 && _paperStage != null) DrawPaperStage();
            else GUILayout.Label($"Step {_step}: not in this scene yet");
        }

        private void DrawPaperStage()
        {
            GUILayout.Label($"Step 2: {_paperStage.Beat} · pieces {_paperStage.PiecesFound}/{_paperStage.PiecesTotal}");
            GUILayout.Label($"Progress {_paperStage.Progress * 100f:0}%");
            GUILayout.HorizontalSlider(_paperStage.Progress, 0f, 1f);
        }

        private void DrawDoorBang()
        {
            foreach (Actor actor in _doorBang.Actors)
                GUILayout.Label($"{actor.name}: stamina {actor.Stamina.Value:0}{(actor.IsBusy ? " · busy" : "")}");
            GUILayout.Label($"B: bang on the door{(_doorBang.CanOrder ? "" : " (not now)")} · L: cut the lights");
        }

        private void DrawVisitorStatuses()
        {
            Camera view = _labelCamera != null ? _labelCamera : Camera.main;
            if (view == null) return;

            for (int i = 0; i < _paperStage.Visitors.Count; i++)
            {
                Vector3 point = view.WorldToScreenPoint(_paperStage.Visitors[i].transform.position + Vector3.up * 2f);
                if (point.z > 0f)
                    GUI.Label(new Rect(point.x - 20f, Screen.height - point.y - 20f, 200f, 22f), _paperStage.StatusOf(i));
            }
        }
    }
}
