using UnityEngine;

namespace FlashAndFriends.Managers
{
    /// <summary>
    /// Central game manager. Handles game state transitions and coordinates
    /// high-level systems (quests, scoring, photo album).
    /// Singleton pattern — persists across scenes.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState CurrentState { get; private set; } = GameState.Playing;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>Transitions to a new game state and broadcasts the change.</summary>
        public void SetState(GameState newState)
        {
            if (CurrentState == newState) return;

            CurrentState = newState;
            OnGameStateChanged(newState);
        }

        private void OnGameStateChanged(GameState state)
        {
            Debug.Log($"[GameManager] State changed to: {state}");

            switch (state)
            {
                case GameState.Playing:
                    break;
                case GameState.Paused:
                    Time.timeScale = 0f;
                    break;
                case GameState.GameOver:
                    Time.timeScale = 0f;
                    break;
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Time.timeScale = 1f;
        }
    }

    public enum GameState
    {
        Playing,
        Paused,
        GameOver
    }
}
