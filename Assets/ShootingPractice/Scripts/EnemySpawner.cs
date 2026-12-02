using System.Collections.Generic;
using UnityEngine;

namespace ShootingPractice
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private EnemyA enemyAPrefab;
        [SerializeField] private EnemyB enemyBPrefab;
        [SerializeField] private EnemyC enemyCPrefab;
        [SerializeField] private Camera targetCamera;
        [SerializeField] private Transform playerTransform;
        [SerializeField, Min(0.1f)] private float spawnInterval = 2f;
        [SerializeField, Min(1)] private int maxActiveEnemies = 10;

        private readonly HashSet<EnemyBase> activeEnemies = new HashSet<EnemyBase>();
        private float spawnTimer;
        public event System.Action<EnemyHealth> EnemyDefeated;

        private void Awake()
        {
            if (targetCamera == null)
                targetCamera = Camera.main;
            if (playerTransform == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    playerTransform = player.transform;
            }
        }

        private void Update()
        {
            if (targetCamera == null || !targetCamera.orthographic)
                return;

            spawnTimer += Time.deltaTime;
            if (spawnTimer < Mathf.Max(spawnInterval, 0.1f))
                return;

            spawnTimer = 0f;
            if (activeEnemies.Count >= Mathf.Max(maxActiveEnemies, 1))
                return;

            SpawnRandomEnemy();
        }

        private void SpawnRandomEnemy()
        {
            EnemyBase[] availablePrefabs = GetAvailablePrefabs();
            if (availablePrefabs.Length == 0)
                return;

            EnemyBase prefab = availablePrefabs[Random.Range(0, availablePrefabs.Length)];
            SpriteRenderer prefabRenderer = prefab.GetComponent<SpriteRenderer>();
            float halfWidth = targetCamera.orthographicSize * targetCamera.aspect;
            float halfSpriteWidth = prefabRenderer != null ? prefabRenderer.bounds.extents.x : 0f;
            float minX = targetCamera.transform.position.x - halfWidth + halfSpriteWidth;
            float maxX = targetCamera.transform.position.x + halfWidth - halfSpriteWidth;
            float spawnX = minX <= maxX ? Random.Range(minX, maxX) : targetCamera.transform.position.x;
            float halfSpriteHeight = prefabRenderer != null ? prefabRenderer.bounds.extents.y : 0f;
            float spawnY = targetCamera.transform.position.y + targetCamera.orthographicSize + halfSpriteHeight;
            Vector3 spawnPosition = new Vector3(spawnX, spawnY, 0f);

            Transform parent = transform.parent;
            EnemyBase enemy = parent != null
                ? Instantiate(prefab, spawnPosition, Quaternion.identity, parent)
                : Instantiate(prefab, spawnPosition, Quaternion.identity);

            enemy.Removed += HandleEnemyRemoved;
            activeEnemies.Add(enemy);
            enemy.Initialize(playerTransform, targetCamera);
            if (enemy.TryGetComponent(out EnemyHealth health))
                health.Defeated += ReportDefeat;
        }

        private void ReportDefeat(EnemyHealth health) => EnemyDefeated?.Invoke(health);

        private EnemyBase[] GetAvailablePrefabs()
        {
            List<EnemyBase> prefabs = new List<EnemyBase>(3);
            if (enemyAPrefab != null) prefabs.Add(enemyAPrefab);
            if (enemyBPrefab != null) prefabs.Add(enemyBPrefab);
            if (enemyCPrefab != null) prefabs.Add(enemyCPrefab);
            return prefabs.ToArray();
        }

        private void HandleEnemyRemoved(EnemyBase enemy)
        {
            activeEnemies.Remove(enemy);
            if (enemy != null)
                enemy.Removed -= HandleEnemyRemoved;
        }

        private void OnDestroy()
        {
            foreach (EnemyBase enemy in activeEnemies)
            {
                if (enemy != null)
                    enemy.Removed -= HandleEnemyRemoved;
            }
            activeEnemies.Clear();
        }
    }
}
