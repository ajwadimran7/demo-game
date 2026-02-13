using UnityEngine;
using UnityEngine.SceneManagement;

namespace SurvivalGame.Core
{
    public enum GameState { MainMenu, Playing, Paused, GameOver }

    public class GameManager : Singleton<GameManager>
    {
        public GameState State { get; private set; } = GameState.MainMenu;
        public int EnemiesKilled { get; private set; }
        public int CurrentWave { get; private set; }
        public float PlayTime { get; private set; }

        private bool _timerRunning;

        protected override void Awake()
        {
            base.Awake();
            SubscribeEvents();
        }

        private void OnDestroy()
        {
            UnsubscribeEvents();
        }

        private void SubscribeEvents()
        {
            GameEvents.OnPlayerDied += HandlePlayerDied;
            GameEvents.OnEnemyKilled += HandleEnemyKilled;
            GameEvents.OnWaveCompleted += HandleWaveCompleted;
        }

        private void UnsubscribeEvents()
        {
            GameEvents.OnPlayerDied -= HandlePlayerDied;
            GameEvents.OnEnemyKilled -= HandleEnemyKilled;
            GameEvents.OnWaveCompleted -= HandleWaveCompleted;
        }

        public void StartGame()
        {
            State = GameState.Playing;
            EnemiesKilled = 0;
            CurrentWave = 0;
            PlayTime = 0f;
            _timerRunning = true;

            GameEvents.FireGameStart();
            StartCoroutine(PlayTimerRoutine());
        }

        public void PauseGame()
        {
            if (State != GameState.Playing) return;

            State = GameState.Paused;
            Time.timeScale = 0f;
            _timerRunning = false;
            GameEvents.FireGamePaused();
        }

        public void ResumeGame()
        {
            if (State != GameState.Paused) return;

            State = GameState.Playing;
            Time.timeScale = 1f;
            _timerRunning = true;
            GameEvents.FireGameResumed();
            StartCoroutine(PlayTimerRoutine());
        }

        public void EndGame(string reason)
        {
            if (State == GameState.GameOver) return;

            State = GameState.GameOver;
            _timerRunning = false;
            Time.timeScale = 0f;
            GameEvents.FireGameOver(reason);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            State = GameState.MainMenu;
            GameEvents.ClearAll();
            SceneManager.LoadScene(0);
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            GameEvents.ClearAll();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void HandlePlayerDied()
        {
            EndGame("You have fallen. Survived " + Mathf.FloorToInt(PlayTime) + " seconds.");
        }

        private void HandleEnemyKilled(GameObject enemy)
        {
            EnemiesKilled++;
        }

        private void HandleWaveCompleted(int wave)
        {
            CurrentWave = wave;
        }

        private System.Collections.IEnumerator PlayTimerRoutine()
        {
            while (_timerRunning)
            {
                yield return new WaitForSeconds(1f);
                if (_timerRunning)
                    PlayTime += 1f;
            }
        }
    }
}
