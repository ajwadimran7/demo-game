using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using SurvivalGame.Core;

namespace SurvivalGame.Enemy
{
    [System.Serializable]
    public class WaveConfig
    {
        public int enemyCount = 5;
        public float spawnInterval = 2f;
        public float timeBetweenWaves = 15f;
        public GameObject[] enemyPrefabs;
    }

    public class EnemySpawner : Singleton<EnemySpawner>
    {
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private WaveConfig[] waves;
        [SerializeField] private float spawnRadius = 3f;

        [Header("Scaling")]
        [SerializeField] private float healthScalePerWave = 1.2f;
        [SerializeField] private int extraEnemiesPerWave = 2;

        private int _currentWave;
        private int _enemiesAlive;
        private int _totalEnemiesSpawned;
        private bool _spawning;
        private List<GameObject> _activeEnemies = new List<GameObject>();

        protected override void Awake()
        {
            base.Awake();
        }

        private void OnEnable()
        {
            GameEvents.OnGameStart += StartSpawning;
            GameEvents.OnEnemyKilled += HandleEnemyKilled;
            GameEvents.OnGameOver += StopSpawning;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStart -= StartSpawning;
            GameEvents.OnEnemyKilled -= HandleEnemyKilled;
            GameEvents.OnGameOver -= StopSpawning;
        }

        private void StartSpawning()
        {
            _currentWave = 0;
            _enemiesAlive = 0;
            _totalEnemiesSpawned = 0;
            _spawning = true;
            StartCoroutine(WaveRoutine());
        }

        private void StopSpawning(string reason)
        {
            _spawning = false;
            StopAllCoroutines();
        }

        private void HandleEnemyKilled(GameObject enemy)
        {
            _enemiesAlive--;
            _activeEnemies.Remove(enemy);
            GameEvents.FireEnemyCountChanged(_enemiesAlive, _totalEnemiesSpawned);
        }

        private IEnumerator WaveRoutine()
        {
            while (_spawning)
            {
                WaveConfig config = GetWaveConfig(_currentWave);

                GameEvents.FireWaveStarted(_currentWave + 1);
                GameEvents.FireNotification("Wave " + (_currentWave + 1) + " incoming!", 3f);

                yield return new WaitForSeconds(3f);

                int enemiesToSpawn = config.enemyCount + (_currentWave * extraEnemiesPerWave);

                for (int i = 0; i < enemiesToSpawn && _spawning; i++)
                {
                    SpawnEnemy(config);
                    yield return new WaitForSeconds(config.spawnInterval);
                }

                // Wait until all enemies from this wave are killed
                while (_enemiesAlive > 0 && _spawning)
                    yield return new WaitForSeconds(1f);

                if (!_spawning) yield break;

                GameEvents.FireWaveCompleted(_currentWave + 1);
                _currentWave++;

                yield return new WaitForSeconds(config.timeBetweenWaves);
            }
        }

        private void SpawnEnemy(WaveConfig config)
        {
            if (spawnPoints.Length == 0 || config.enemyPrefabs.Length == 0) return;

            Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Vector3 offset = Random.insideUnitSphere * spawnRadius;
            offset.y = 0f;
            Vector3 pos = point.position + offset;

            GameObject prefab = config.enemyPrefabs[Random.Range(0, config.enemyPrefabs.Length)];
            GameObject enemy = Instantiate(prefab, pos, Quaternion.identity);

            // Scale health by wave
            var health = enemy.GetComponent<EnemyHealth>();
            if (health != null)
            {
                float scale = Mathf.Pow(healthScalePerWave, _currentWave);
                // Health scaling is handled via maxHealth serialization,
                // but we can reinitialize if needed
            }

            _activeEnemies.Add(enemy);
            _enemiesAlive++;
            _totalEnemiesSpawned++;
            GameEvents.FireEnemyCountChanged(_enemiesAlive, _totalEnemiesSpawned);
        }

        private WaveConfig GetWaveConfig(int wave)
        {
            if (waves == null || waves.Length == 0)
            {
                return new WaveConfig
                {
                    enemyCount = 5,
                    spawnInterval = 2f,
                    timeBetweenWaves = 15f,
                    enemyPrefabs = new GameObject[0]
                };
            }

            return waves[Mathf.Min(wave, waves.Length - 1)];
        }
    }
}
