using UnityEngine;

namespace ShootingPractice
{
    public enum EnemyFireMode
    {
        StraightDown,
        AimAtPlayer
    }

    public class EnemyShooter : MonoBehaviour
    {
        [SerializeField] private EnemyBullet bulletPrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField, Min(0.1f)] private float fireInterval = 2f;
        [SerializeField, Min(0f)] private float bulletSpeed = 5f;
        [SerializeField] private EnemyFireMode fireMode = EnemyFireMode.StraightDown;

        private EnemyBase enemyBase;
        private Transform targetPlayer;
        private float fireTimer;

        private void Awake()
        {
            enemyBase = GetComponent<EnemyBase>();
        }

        private void Start()
        {
            if (enemyBase != null)
                targetPlayer = enemyBase.TargetPlayer;

            if (targetPlayer == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    targetPlayer = player.transform;
            }
        }

        private void OnDisable()
        {
            fireTimer = 0f;
        }

        private void Update()
        {
            if (enemyBase == null || !enemyBase.isActiveAndEnabled || enemyBase.IsBeingRemoved
                || bulletPrefab == null)
                return;

            fireTimer += Time.deltaTime;
            float interval = Mathf.Max(fireInterval, 0.1f);
            if (fireTimer < interval)
                return;

            fireTimer -= interval;
            Fire();
        }

        private void Fire()
        {
            Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position;
            Vector2 direction = Vector2.down;

            if (fireMode == EnemyFireMode.AimAtPlayer && targetPlayer != null)
            {
                Vector2 toPlayer = (Vector2)targetPlayer.position - (Vector2)spawnPosition;
                if (toPlayer.sqrMagnitude > 0.0001f)
                    direction = toPlayer.normalized;
            }

            EnemyBullet bullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);
            bullet.Initialize(direction, bulletSpeed);
        }
    }
}
