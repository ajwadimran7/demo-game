using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using SurvivalGame.Core;

namespace SurvivalGame.UI
{
    public class HUDController : MonoBehaviour
    {
        [Header("Health")]
        [SerializeField] private Slider healthBar;
        [SerializeField] private Text healthText;

        [Header("Survival")]
        [SerializeField] private Slider hungerBar;
        [SerializeField] private Slider thirstBar;
        [SerializeField] private Slider staminaBar;

        [Header("Combat")]
        [SerializeField] private Text waveText;
        [SerializeField] private Text enemyCountText;
        [SerializeField] private Text weaponText;

        [Header("Environment")]
        [SerializeField] private Text dayText;
        [SerializeField] private Text timeText;

        [Header("Notifications")]
        [SerializeField] private Text notificationText;
        [SerializeField] private Text interactionText;

        [Header("Crosshair")]
        [SerializeField] private GameObject crosshair;

        private Coroutine _notificationRoutine;

        private void OnEnable()
        {
            GameEvents.OnPlayerHealthChanged += UpdateHealth;
            GameEvents.OnHungerChanged += UpdateHunger;
            GameEvents.OnThirstChanged += UpdateThirst;
            GameEvents.OnStaminaChanged += UpdateStamina;
            GameEvents.OnWaveStarted += UpdateWave;
            GameEvents.OnEnemyCountChanged += UpdateEnemyCount;
            GameEvents.OnWeaponEquipped += UpdateWeapon;
            GameEvents.OnDayNightChanged += UpdateDayNight;
            GameEvents.OnTimeOfDayChanged += UpdateTime;
            GameEvents.OnNotification += ShowNotification;
            GameEvents.OnInteractionPrompt += ShowInteraction;
            GameEvents.OnInteractionPromptHidden += HideInteraction;
        }

        private void OnDisable()
        {
            GameEvents.OnPlayerHealthChanged -= UpdateHealth;
            GameEvents.OnHungerChanged -= UpdateHunger;
            GameEvents.OnThirstChanged -= UpdateThirst;
            GameEvents.OnStaminaChanged -= UpdateStamina;
            GameEvents.OnWaveStarted -= UpdateWave;
            GameEvents.OnEnemyCountChanged -= UpdateEnemyCount;
            GameEvents.OnWeaponEquipped -= UpdateWeapon;
            GameEvents.OnDayNightChanged -= UpdateDayNight;
            GameEvents.OnTimeOfDayChanged -= UpdateTime;
            GameEvents.OnNotification -= ShowNotification;
            GameEvents.OnInteractionPrompt -= ShowInteraction;
            GameEvents.OnInteractionPromptHidden -= HideInteraction;
        }

        private void UpdateHealth(float current, float max)
        {
            if (healthBar != null) healthBar.value = current / max;
            if (healthText != null) healthText.text = Mathf.CeilToInt(current) + "/" + Mathf.CeilToInt(max);
        }

        private void UpdateHunger(float normalized)
        {
            if (hungerBar != null) hungerBar.value = normalized;
        }

        private void UpdateThirst(float normalized)
        {
            if (thirstBar != null) thirstBar.value = normalized;
        }

        private void UpdateStamina(float normalized)
        {
            if (staminaBar != null) staminaBar.value = normalized;
        }

        private void UpdateWave(int wave)
        {
            if (waveText != null) waveText.text = "Wave " + wave;
        }

        private void UpdateEnemyCount(int alive, int total)
        {
            if (enemyCountText != null) enemyCountText.text = "Enemies: " + alive;
        }

        private void UpdateWeapon(WeaponData weapon)
        {
            if (weaponText != null) weaponText.text = weapon.weaponName;
        }

        private void UpdateDayNight(bool isDay)
        {
            // Visual feedback handled by DayNightCycle lighting
        }

        private void UpdateTime(float normalized)
        {
            if (timeText == null) return;

            int hours = Mathf.FloorToInt(normalized * 24f);
            int minutes = Mathf.FloorToInt((normalized * 24f - hours) * 60f);
            timeText.text = string.Format("{0:D2}:{1:D2}", hours, minutes);
        }

        private void ShowNotification(string message, float duration)
        {
            if (notificationText == null) return;

            if (_notificationRoutine != null)
                StopCoroutine(_notificationRoutine);

            _notificationRoutine = StartCoroutine(NotificationRoutine(message, duration));
        }

        private IEnumerator NotificationRoutine(string message, float duration)
        {
            notificationText.text = message;
            notificationText.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(duration);
            notificationText.gameObject.SetActive(false);
            _notificationRoutine = null;
        }

        private void ShowInteraction(string prompt)
        {
            if (interactionText != null)
            {
                interactionText.text = prompt;
                interactionText.gameObject.SetActive(true);
            }
        }

        private void HideInteraction()
        {
            if (interactionText != null)
                interactionText.gameObject.SetActive(false);
        }
    }
}
