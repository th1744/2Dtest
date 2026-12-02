using UnityEngine;

namespace ShootingPractice
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float speed = 8f;
        [SerializeField] private float lifetime = 2f;
        [SerializeField, Min(1)] private int damage = 10;

        private Rigidbody2D rb;
        private bool consumed;
        private Vector2 direction = Vector2.up;
        private bool seeksTarget;
        private EnemyHealth target;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            rb.linearVelocity = direction * speed;
            if (seeksTarget)
            {
                float nearest = float.PositiveInfinity;
                foreach (EnemyHealth enemy in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
                {
                    Vector2 offset = enemy.transform.position - transform.position;
                    if (enemy.gameObject.scene != gameObject.scene || enemy.CurrentHealth <= 0 || offset.y < 0f
                        || offset.sqrMagnitude >= nearest)
                        continue;

                    nearest = offset.sqrMagnitude;
                    target = enemy;
                }
            }
            Destroy(gameObject, lifetime);
        }

        public void Configure(Vector2 heading, Sprite sprite, bool homing = false)
        {
            direction = heading.normalized;
            seeksTarget = homing;
            if (sprite != null && TryGetComponent(out SpriteRenderer renderer))
                renderer.sprite = sprite;
        }

        private void FixedUpdate()
        {
            if (target == null || target.CurrentHealth <= 0)
                return;

            Vector2 heading = (Vector2)target.transform.position - rb.position;
            if (heading.sqrMagnitude > 0.001f)
                rb.linearVelocity = Vector2.Lerp(rb.linearVelocity.normalized, heading.normalized, 0.12f).normalized * speed;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (consumed || other.GetComponentInParent<PlayerHealth>() != null)
                return;

            MonoBehaviour[] components = other.GetComponentsInParent<MonoBehaviour>();
            foreach (MonoBehaviour component in components)
            {
                if (!(component is IDamageable damageable) || component is PlayerHealth)
                    continue;

                consumed = true;
                damageable.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }
        }
    }
}
