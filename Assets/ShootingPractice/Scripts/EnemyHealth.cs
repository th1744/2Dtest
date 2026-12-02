using System;
using UnityEngine;

namespace ShootingPractice
{
    public class EnemyHealth : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1)] private int maxHealth = 10;
        [SerializeField] private ExplosionEffect explosionPrefab;

        private int currentHealth;
        private bool isDead;

        public int CurrentHealth => currentHealth;
        public int MaxHealth => maxHealth;
        public event Action Damaged;
        public event Action<EnemyHealth> Defeated;

        private void Awake()
        {
            currentHealth = Mathf.Max(maxHealth, 1);
        }

        public void TakeDamage(int damage)
        {
            if (isDead || damage <= 0)
                return;

            currentHealth = Mathf.Max(currentHealth - damage, 0);
            Damaged?.Invoke();
            if (currentHealth == 0)
                Die();
        }

        private void Die()
        {
            if (isDead)
                return;

            isDead = true;
            EnemyBase enemyBase = GetComponent<EnemyBase>();
            if (enemyBase != null)
                enemyBase.MarkForRemoval();
            if (explosionPrefab != null)
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Defeated?.Invoke(this);
            Destroy(gameObject);
        }
    }
}
