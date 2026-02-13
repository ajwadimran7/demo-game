using UnityEngine;
using System.Collections;
using SurvivalGame.Core;

namespace SurvivalGame.Player
{
    public class SurvivalStats : MonoBehaviour
    {
        [Header("Hunger")]
        [SerializeField] private float maxHunger = 100f;
        [SerializeField] private float hungerDrainRate = 1f; // per second
        [SerializeField] private float starvingDamage = 5f;

        [Header("Thirst")]
        [SerializeField] private float maxThirst = 100f;
        [SerializeField] private float thirstDrainRate = 1.5f;
        [SerializeField] private float dehydrationDamage = 8f;

        [Header("Stamina")]
        [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float staminaDrainRate = 15f;
        [SerializeField] private float staminaRegenRate = 10f;

        public float Hunger { get; private set; }
        public float Thirst { get; private set; }
        public float Stamina { get; private set; }

        private PlayerHealth _playerHealth;
        private bool _isActive;

        private void Awake()
        {
            _playerHealth = GetComponent<PlayerHealth>();
            Hunger = maxHunger;
            Thirst = maxThirst;
            Stamina = maxStamina;
        }

        private void OnEnable()
        {
            GameEvents.OnGameStart += OnGameStart;
            GameEvents.OnGameOver += OnGameOver;
            GameEvents.OnStaminaChanged += OnStaminaDrain;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStart -= OnGameStart;
            GameEvents.OnGameOver -= OnGameOver;
            GameEvents.OnStaminaChanged -= OnStaminaDrain;
        }

        private void OnGameStart()
        {
            Hunger = maxHunger;
            Thirst = maxThirst;
            Stamina = maxStamina;
            _isActive = true;
            StartCoroutine(DrainRoutine());
            StartCoroutine(StaminaRegenRoutine());
        }

        private void OnGameOver(string reason)
        {
            _isActive = false;
            StopAllCoroutines();
        }

        /// <summary>
        /// Periodic drain coroutine instead of Update - fires events only when values change.
        /// </summary>
        private IEnumerator DrainRoutine()
        {
            while (_isActive)
            {
                yield return new WaitForSeconds(1f);

                // Drain hunger
                Hunger = Mathf.Max(0f, Hunger - hungerDrainRate);
                GameEvents.FireHungerChanged(Hunger / maxHunger);

                if (Hunger <= 0f && _playerHealth != null)
                    _playerHealth.TakeDamage(starvingDamage * Time.deltaTime);

                // Drain thirst
                Thirst = Mathf.Max(0f, Thirst - thirstDrainRate);
                GameEvents.FireThirstChanged(Thirst / maxThirst);

                if (Thirst <= 0f && _playerHealth != null)
                    _playerHealth.TakeDamage(dehydrationDamage * Time.deltaTime);
            }
        }

        private IEnumerator StaminaRegenRoutine()
        {
            while (_isActive)
            {
                yield return new WaitForSeconds(0.2f);

                if (Stamina < maxStamina)
                {
                    Stamina = Mathf.Min(maxStamina, Stamina + staminaRegenRate * 0.2f);
                    GameEvents.FireStaminaChanged(Stamina / maxStamina);
                }
            }
        }

        private void OnStaminaDrain(float amount)
        {
            // Negative values are drain (from sprinting), positive are unused here
            if (amount < 0f)
            {
                Stamina = Mathf.Max(0f, Stamina + amount * staminaDrainRate);
                GameEvents.FireStaminaChanged(Stamina / maxStamina);
            }
        }

        public void RestoreHunger(float amount)
        {
            Hunger = Mathf.Min(maxHunger, Hunger + amount);
            GameEvents.FireHungerChanged(Hunger / maxHunger);
        }

        public void RestoreThirst(float amount)
        {
            Thirst = Mathf.Min(maxThirst, Thirst + amount);
            GameEvents.FireThirstChanged(Thirst / maxThirst);
        }

        public bool HasStamina(float amount = 1f) => Stamina >= amount;
    }
}
