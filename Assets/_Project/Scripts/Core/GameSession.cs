using UnityEngine;

namespace BunkerMaster.Core
{
    /// <summary>Runs the game timer, which starts together with step 2. Winning and losing come later.</summary>
    public class GameSession : MonoBehaviour
    {
        private const int FirstTimedStep = 2;

        [SerializeField] private GameSettings _settings;

        public GameTimer Timer { get; private set; }

        private void OnEnable() => EventBus.Subscribe<StageStarted>(OnStageStarted);

        private void OnDisable() => EventBus.Unsubscribe<StageStarted>(OnStageStarted);

        private void Update() => Timer?.Tick(Time.deltaTime);

        private void OnStageStarted(StageStarted stage)
        {
            if (stage.Step == FirstTimedStep) Timer = new GameTimer(_settings.GameLength);
        }
    }
}
