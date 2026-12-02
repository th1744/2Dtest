using UnityEngine;

namespace ShootingPractice
{
    public class BossController : EnemyBase
    {
        [SerializeField] private Sprite[] flightFrames;
        [SerializeField] private Sprite hitFrame;
        [SerializeField] private Sprite[] bulletSprites;
        [SerializeField] private EnemyBullet bulletPrefab;

        private EnemyHealth health;
        private float age;
        private float nextShot = 1.2f;
        private float hitUntil;
        private int volley;
        private float nextContactAt;

        protected override void Awake()
        {
            base.Awake();
            health = GetComponent<EnemyHealth>();
            health.Damaged += ShowHit;
        }

        protected override void Move()
        {
            if (cachedCamera == null || health.CurrentHealth <= 0)
                return;

            age += Time.deltaTime;
            Vector3 center = cachedCamera.transform.position;
            float amplitude = Mathf.Min(2.8f, cachedCamera.orthographicSize * cachedCamera.aspect * 0.55f);
            Vector3 destination = new Vector3(
                ClampToCameraX(center.x + Mathf.Sin(age * 0.8f) * amplitude),
                center.y + cachedCamera.orthographicSize * 0.45f, 0f);
            transform.position = Vector3.MoveTowards(transform.position, destination, moveSpeed * Time.deltaTime);

            if (spriteRenderer != null && flightFrames.Length > 0)
                spriteRenderer.sprite = Time.time < hitUntil ? hitFrame : flightFrames[(int)(age * 8f) % flightFrames.Length];

            if (bulletPrefab != null && bulletSprites.Length > 0 && age >= nextShot)
            {
                bool finalPhase = health.CurrentHealth * 2 <= health.MaxHealth;
                nextShot = age + (finalPhase ? 0.65f : 1.15f);
                FireVolley(finalPhase);
            }
        }

        protected override void OnTriggerEnter2D(Collider2D other)
        {
            if (Time.time < nextContactAt || health.CurrentHealth <= 0)
                return;

            PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
            if (player == null)
                return;

            nextContactAt = Time.time + 1f;
            player.TakeContactDamage();
        }

        private void ShowHit() => hitUntil = Time.time + 0.12f;

        private void FireVolley(bool finalPhase)
        {
            int pattern = volley++ % bulletSprites.Length;
            Vector3 origin = transform.position + Vector3.down * spriteRenderer.bounds.extents.y;
            Vector2 aim = pattern == 1 && TargetPlayer != null
                ? ((Vector2)(TargetPlayer.position - origin)).normalized : Vector2.down;
            int sideShots = finalPhase ? 2 : 1;
            for (int i = -sideShots; i <= sideShots; i++)
            {
                Vector2 direction = Quaternion.Euler(0f, 0f, i * (pattern == 2 ? 22f : 14f)) * aim;
                EnemyBullet bullet = Instantiate(bulletPrefab, origin, Quaternion.identity);
                bullet.Initialize(direction, pattern == 0 ? 4.2f : 5.4f);
                bullet.GetComponent<SpriteRenderer>().sprite = bulletSprites[pattern];
            }
        }
    }
}
