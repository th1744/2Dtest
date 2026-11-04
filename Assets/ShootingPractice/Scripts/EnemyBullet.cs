using UnityEngine;

namespace ShootingPractice
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyBullet : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float speed = 5f;
        [SerializeField, Min(1)] private int damage = 10;
        [SerializeField, Min(0.1f)] private float lifetime = 4f;

        private Rigidbody2D rb;
        private SpriteRenderer spriteRenderer;
        private Camera cachedCamera;
        private bool initialized;
        private bool consumed;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            cachedCamera = Camera.main;
        }

        private void Start()
        {
            if (!initialized)
                Initialize(Vector2.down, speed);

            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            if (cachedCamera == null || !cachedCamera.orthographic)
                return;

            Bounds bounds = spriteRenderer != null
                ? spriteRenderer.bounds
                : new Bounds(transform.position, Vector3.zero);
            Vector3 cameraPosition = cachedCamera.transform.position;
            float halfHeight = cachedCamera.orthographicSize;
            float halfWidth = halfHeight * cachedCamera.aspect;

            if (bounds.max.x < cameraPosition.x - halfWidth
                || bounds.min.x > cameraPosition.x + halfWidth
                || bounds.max.y < cameraPosition.y - halfHeight
                || bounds.min.y > cameraPosition.y + halfHeight)
                Destroy(gameObject);
        }

        public void Initialize(Vector2 direction, float bulletSpeed)
        {
            if (direction.sqrMagnitude < 0.0001f)
                direction = Vector2.down;

            speed = Mathf.Max(bulletSpeed, 0f);
            rb.linearVelocity = direction.normalized * speed;
            initialized = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (consumed)
                return;

            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
            if (playerHealth == null)
                return;

            consumed = true;
            playerHealth.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
