using UnityEngine;
using UnityEngine.UI;
using SurvivalGame.Core;

namespace SurvivalGame.UI
{
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private Text gameOverText;
        [SerializeField] private Text statsText;

        private void OnEnable()
        {
            GameEvents.OnGameOver += ShowGameOver;
        }

        private void OnDisable()
        {
            GameEvents.OnGameOver -= ShowGameOver;
        }

        private void ShowGameOver(string reason)
        {
            if (gameOverText != null)
                gameOverText.text = reason;

            if (statsText != null)
            {
                var gm = GameManager.Instance;
                statsText.text = string.Format(
                    "Enemies Killed: {0}\nWaves Survived: {1}\nTime Survived: {2}s",
                    gm.EnemiesKilled,
                    gm.CurrentWave,
                    Mathf.FloorToInt(gm.PlayTime)
                );
            }
        }

        public void OnRestartClicked()
        {
            GameManager.Instance.RestartGame();
        }

        public void OnMainMenuClicked()
        {
            GameManager.Instance.ReturnToMainMenu();
        }
    }
}
