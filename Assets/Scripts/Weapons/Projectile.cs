using UnityEngine;
using SurvivalGame.Core;
using SurvivalGame.Enemy;

namespace SurvivalGame.Weapons
{
    [RequireComponent(typeof(Rigidbody))]
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float speed = 30f;
        [SerializeField] private float lifetime = 5f;
        [SerializeField] private GameObject hitEffect;

        private float _damage;
        private LayerMask _targetMask;
        private Rigidbody _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.useGravity = false;
            _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }

        public void Initialize(float damage, LayerMask targetMask)
        {
            _damage = damage;
            _targetMask = targetMask;
            _rb.velocity = transform.forward * speed;
            Destroy(gameObject, lifetime);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (((1 << other.gameObject.layer) & _targetMask) == 0) return;

            var enemyHealth = other.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(_damage);
                GameEvents.FireEnemyDamaged(_damage);
            }

            if (hitEffect != null)
                Instantiate(hitEffect, transform.position, Quaternion.identity);

            Destroy(gameObject);
        }
    }
}
