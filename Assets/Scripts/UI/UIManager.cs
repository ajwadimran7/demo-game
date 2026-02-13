using UnityEngine;
using SurvivalGame.Core;

namespace SurvivalGame.UI
{
    public class UIManager : Singleton<UIManager>
    {
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private GameObject craftingPanel;

        private bool _inventoryOpen;

        private void OnEnable()
        {
            GameEvents.OnGameStart += OnGameStart;
            GameEvents.OnGameOver += OnGameOver;
            GameEvents.OnGamePaused += OnPaused;
            GameEvents.OnGameResumed += OnResumed;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStart -= OnGameStart;
            GameEvents.OnGameOver -= OnGameOver;
            GameEvents.OnGamePaused -= OnPaused;
            GameEvents.OnGameResumed -= OnResumed;
        }

        // Menu input requires per-frame polling
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                TogglePause();

            if (Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.I))
                ToggleInventory();

            if (Input.GetKeyDown(KeyCode.C))
                ToggleCrafting();
        }

        private void OnGameStart()
        {
            SetPanel(hudPanel, true);
            SetPanel(pausePanel, false);
            SetPanel(gameOverPanel, false);
            SetPanel(inventoryPanel, false);
            SetPanel(craftingPanel, false);
        }

        private void OnGameOver(string reason)
        {
            SetPanel(gameOverPanel, true);
            SetPanel(hudPanel, false);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void OnPaused()
        {
            SetPanel(pausePanel, true);
        }

        private void OnResumed()
        {
            SetPanel(pausePanel, false);
            SetPanel(inventoryPanel, false);
            SetPanel(craftingPanel, false);
        }

        private void TogglePause()
        {
            if (GameManager.Instance.State == GameState.Playing)
                GameManager.Instance.PauseGame();
            else if (GameManager.Instance.State == GameState.Paused)
                GameManager.Instance.ResumeGame();
        }

        private void ToggleInventory()
        {
            if (GameManager.Instance.State != GameState.Playing &&
                GameManager.Instance.State != GameState.Paused) return;

            _inventoryOpen = !_inventoryOpen;
            SetPanel(inventoryPanel, _inventoryOpen);

            if (_inventoryOpen)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private void ToggleCrafting()
        {
            if (GameManager.Instance.State != GameState.Playing) return;

            bool active = craftingPanel != null && !craftingPanel.activeSelf;
            SetPanel(craftingPanel, active);

            Cursor.lockState = active ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = active;
        }

        private void SetPanel(GameObject panel, bool active)
        {
            if (panel != null)
                panel.SetActive(active);
        }
    }
}
