using UnityEngine;
using System.Collections;
using SurvivalGame.Core;

namespace SurvivalGame.Player
{
    public class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private Transform attackPoint;
        [SerializeField] private LayerMask enemyLayer;
        [SerializeField] private LayerMask resourceLayer;

        private WeaponData _currentWeapon;
        private float _lastAttackTime;
        private bool _canAttack = true;
        private AudioSource _audioSource;

        public WeaponData CurrentWeapon => _currentWeapon;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            if (_audioSource == null)
                _audioSource = gameObject.AddComponent<AudioSource>();
        }

        private void OnEnable()
        {
            GameEvents.OnGameOver += OnGameOver;
            GameEvents.OnGameStart += OnGameStart;
        }

        private void OnDisable()
        {
            GameEvents.OnGameOver -= OnGameOver;
            GameEvents.OnGameStart -= OnGameStart;
        }

        // Input polling requires Update - kept minimal
        private void Update()
        {
            if (!_canAttack || _currentWeapon == null) return;
            if (GameManager.Instance.State != GameState.Playing) return;

            if (Input.GetMouseButton(0) && Time.time >= _lastAttackTime + 1f / _currentWeapon.attackRate)
            {
                _lastAttackTime = Time.time;
                Attack();
            }
        }

        public void EquipWeapon(WeaponData weapon)
        {
            _currentWeapon = weapon;
            GameEvents.FireWeaponEquipped(weapon);
            GameEvents.FireNotification("Equipped " + weapon.weaponName);
        }

        private void Attack()
        {
            if (_currentWeapon.attackSound != null)
                _audioSource.PlayOneShot(_currentWeapon.attackSound);

            GameEvents.FireWeaponFired();

            switch (_currentWeapon.weaponType)
            {
                case WeaponType.Melee:
                    MeleeAttack();
                    break;
                case WeaponType.Ranged:
                    RangedAttack();
                    break;
            }
        }

        private void MeleeAttack()
        {
            Vector3 origin = attackPoint != null ? attackPoint.position : transform.position + transform.forward;
            Collider[] hits = Physics.OverlapSphere(origin, _currentWeapon.range, enemyLayer | resourceLayer);

            foreach (var hit in hits)
            {
                var enemyHealth = hit.GetComponent<Enemy.EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(_currentWeapon.damage);
                    GameEvents.FireEnemyDamaged(_currentWeapon.damage);

                    if (_currentWeapon.hitSound != null)
                        _audioSource.PlayOneShot(_currentWeapon.hitSound);
                    continue;
                }

                var resource = hit.GetComponent<ResourceNode>();
                if (resource != null)
                    resource.Gather(_currentWeapon.damage);
            }
        }

        private void RangedAttack()
        {
            if (_currentWeapon.projectilePrefab == null || attackPoint == null) return;

            GameObject proj = Instantiate(_currentWeapon.projectilePrefab, attackPoint.position, attackPoint.rotation);
            var bullet = proj.GetComponent<Projectile>();
            if (bullet != null)
                bullet.Initialize(_currentWeapon.damage, enemyLayer);
        }

        private void OnGameOver(string reason) => _canAttack = false;
        private void OnGameStart() => _canAttack = true;
    }
}
