using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using SurvivalGame.Core;
using SurvivalGame.Player;

namespace SurvivalGame.Enemy
{
    [RequireComponent(typeof(NavMeshAgent), typeof(EnemyHealth))]
    public class EnemyAI : MonoBehaviour
    {
        public enum EnemyState { Idle, Patrol, Chase, Attack, Dead }

        [Header("Detection")]
        [SerializeField] private float detectionRange = 15f;
        [SerializeField] private float attackRange = 2f;
        [SerializeField] private float loseTargetRange = 25f;

        [Header("Combat")]
        [SerializeField] private float attackDamage = 10f;
        [SerializeField] private float attackCooldown = 1.5f;

        [Header("Patrol")]
        [SerializeField] private float patrolRadius = 10f;
        [SerializeField] private float patrolWaitTime = 3f;

        [Header("Drops")]
        [SerializeField] private ItemData[] dropItems;
        [SerializeField] private int minDrops;
        [SerializeField] private int maxDrops = 1;

        private NavMeshAgent _agent;
        private EnemyHealth _health;
        private Transform _player;
        private EnemyState _state = EnemyState.Idle;
        private Vector3 _spawnPoint;
        private bool _isActive;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _health = GetComponent<EnemyHealth>();
            _spawnPoint = transform.position;
        }

        private void OnEnable()
        {
            GameEvents.OnGameOver += OnGameOver;
            GameEvents.OnGameStart += OnGameStart;

            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                _player = playerObj.transform;

            _isActive = true;
            StartCoroutine(StateMachineRoutine());
        }

        private void OnDisable()
        {
            GameEvents.OnGameOver -= OnGameOver;
            GameEvents.OnGameStart -= OnGameStart;
            _isActive = false;
        }

        /// <summary>
        /// Coroutine-based state machine replaces Update entirely.
        /// Evaluates state transitions at intervals instead of every frame.
        /// </summary>
        private IEnumerator StateMachineRoutine()
        {
            while (_isActive && !_health.IsDead)
            {
                switch (_state)
                {
                    case EnemyState.Idle:
                        yield return StartCoroutine(IdleState());
                        break;
                    case EnemyState.Patrol:
                        yield return StartCoroutine(PatrolState());
                        break;
                    case EnemyState.Chase:
                        yield return StartCoroutine(ChaseState());
                        break;
                    case EnemyState.Attack:
                        yield return StartCoroutine(AttackState());
                        break;
                }
                yield return null;
            }
        }

        private IEnumerator IdleState()
        {
            _agent.isStopped = true;
            float waitTime = Random.Range(1f, patrolWaitTime);
            float elapsed = 0f;

            while (elapsed < waitTime)
            {
                if (PlayerInRange(detectionRange))
                {
                    _state = EnemyState.Chase;
                    yield break;
                }
                elapsed += 0.3f;
                yield return new WaitForSeconds(0.3f);
            }

            _state = EnemyState.Patrol;
        }

        private IEnumerator PatrolState()
        {
            Vector3 randomPoint = _spawnPoint + Random.insideUnitSphere * patrolRadius;
            randomPoint.y = _spawnPoint.y;

            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit navHit, patrolRadius, NavMesh.AllAreas))
            {
                _agent.isStopped = false;
                _agent.SetDestination(navHit.position);

                while (_agent.pathPending || _agent.remainingDistance > 1f)
                {
                    if (PlayerInRange(detectionRange))
                    {
                        _state = EnemyState.Chase;
                        yield break;
                    }
                    yield return new WaitForSeconds(0.3f);
                }
            }

            _state = EnemyState.Idle;
        }

        private IEnumerator ChaseState()
        {
            _agent.isStopped = false;

            while (_player != null)
            {
                float dist = Vector3.Distance(transform.position, _player.position);

                if (dist > loseTargetRange)
                {
                    _state = EnemyState.Idle;
                    yield break;
                }

                if (dist <= attackRange)
                {
                    _state = EnemyState.Attack;
                    yield break;
                }

                _agent.SetDestination(_player.position);
                yield return new WaitForSeconds(0.2f);
            }

            _state = EnemyState.Idle;
        }

        private IEnumerator AttackState()
        {
            _agent.isStopped = true;

            if (_player != null)
            {
                transform.LookAt(new Vector3(_player.position.x, transform.position.y, _player.position.z));
                var playerHealth = _player.GetComponent<PlayerHealth>();
                playerHealth?.TakeDamage(attackDamage);
            }

            yield return new WaitForSeconds(attackCooldown);

            if (_player != null && Vector3.Distance(transform.position, _player.position) <= attackRange)
                _state = EnemyState.Attack;
            else
                _state = EnemyState.Chase;
        }

        private bool PlayerInRange(float range)
        {
            return _player != null && Vector3.Distance(transform.position, _player.position) <= range;
        }

        private void OnGameOver(string reason)
        {
            _isActive = false;
            _agent.isStopped = true;
            StopAllCoroutines();
        }

        private void OnGameStart()
        {
            _isActive = true;
            StartCoroutine(StateMachineRoutine());
        }
    }
}
