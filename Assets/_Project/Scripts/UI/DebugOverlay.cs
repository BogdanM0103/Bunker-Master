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
        [SerializeField] private OpeningSequence _opening;
        [SerializeField] private VisitorFearMeter _fearMeter;
        [SerializeField] private bool _visible = true;

        private int _countdown;

        private void OnEnable() => EventBus.Subscribe<CountdownTicked>(OnCountdown);

        private void OnDisable() => EventBus.Unsubscribe<CountdownTicked>(OnCountdown);

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame) _visible = !_visible;
        }

        private void OnCountdown(CountdownTicked tick) => _countdown = tick.Number;

        private void OnGUI()
        {
            if (!_visible) return;

            GUILayout.BeginArea(new Rect(10f, 10f, 320f, 110f), GUI.skin.box);
            if (_opening != null) GUILayout.Label($"Step 1: {_opening.Beat}");
            if (_countdown > 0) GUILayout.Label($"Countdown: {_countdown}");
            if (_fearMeter != null)
                GUILayout.Label($"Visitor fear {_fearMeter.Value:0} · {_fearMeter.State} · fill ×{FearModel.SearchEfficiency(_fearMeter.Value):0.00}");
            GUILayout.EndArea();
        }
    }
}
