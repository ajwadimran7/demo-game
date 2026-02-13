using UnityEngine;
using SurvivalGame.Core;

namespace SurvivalGame.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;

        public float CurrentHealth { get; private set; }
        public float MaxHealth => maxHealth;
        public bool IsDead => CurrentHealth <= 0f;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        private void OnEnable()
        {
            GameEvents.OnGameStart += OnGameStart;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStart -= OnGameStart;
        }

        private void OnGameStart()
        {
            CurrentHealth = maxHealth;
            GameEvents.FirePlayerHealthChanged(CurrentHealth, maxHealth);
        }

        public void TakeDamage(float damage)
        {
            if (IsDead) return;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - damage);
            GameEvents.FirePlayerHealthChanged(CurrentHealth, maxHealth);

            if (CurrentHealth <= 0f)
                GameEvents.FirePlayerDied();
        }

        public void Heal(float amount)
        {
            if (IsDead) return;

            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
            GameEvents.FirePlayerHealthChanged(CurrentHealth, maxHealth);
        }
    }
}
