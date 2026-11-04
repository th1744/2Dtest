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

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            rb.linearVelocity = Vector2.up * speed;
            Destroy(gameObject, lifetime);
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
