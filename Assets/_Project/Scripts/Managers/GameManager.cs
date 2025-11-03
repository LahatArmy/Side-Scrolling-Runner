using System.Collections;
using UnityEngine;
using Project.Core;

namespace Project.Managers
{
    public enum GameState
    {
        MainMenu,
        GameLoading,
        GameStarting,
        GamePlaying,
        GamePaused,
        GameOver,
        GameVictory
    }

    public class GameManager : Singleton<GameManager>
    {
        public GameState CurrentState { get; private set; } = GameState.MainMenu;

        protected override void Awake()
        {
            base.Awake();
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            Debug.Log("[GameManager] Initialized. Starting state: " + CurrentState);
            StartCoroutine(BootstrapDemoFlow());
        }

        public void SetState(GameState nextState)
        {
            if (nextState == CurrentState)
            {
                return;
            }

            var previous = CurrentState;
            CurrentState = nextState;
            Debug.Log($"[GameManager] State changed: {previous} -> {nextState}");
            EventManager.RaiseGameStateChanged(previous, nextState);
        }

        private IEnumerator BootstrapDemoFlow()
        {
            // Simple demo flow with logs to verify state transitions during Phase 1
            yield return null;
            SetState(GameState.GameLoading);
            yield return new WaitForSeconds(0.5f);
            SetState(GameState.GameStarting);
            yield return new WaitForSeconds(1.0f);
            SetState(GameState.GamePlaying);
        }
    }
}


