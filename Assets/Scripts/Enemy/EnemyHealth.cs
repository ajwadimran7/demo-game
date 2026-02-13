using UnityEngine;
using SurvivalGame.Core;

namespace SurvivalGame.Enemy
{
    public class EnemyHealth : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 50f;
        [SerializeField] private GameObject deathEffect;

        public float CurrentHealth { get; private set; }
        public bool IsDead { get; private set; }

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public void TakeDamage(float damage)
        {
            if (IsDead) return;

            CurrentHealth -= damage;

            if (CurrentHealth <= 0f)
                Die();
        }

        private void Die()
        {
            IsDead = true;

            if (deathEffect != null)
                Instantiate(deathEffect, transform.position, Quaternion.identity);

            GameEvents.FireEnemyKilled(gameObject);
            Destroy(gameObject);
        }
    }
}
