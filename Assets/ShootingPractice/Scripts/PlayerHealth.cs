using System;
using UnityEngine;

namespace ShootingPractice
{
    public class PlayerHealth : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1)] private int maxHealth = 100;
        [SerializeField, Min(0)] private int contactDamage = 10;
        [SerializeField, Min(0f)] private float invulnerabilityDuration = 1f;

        private int currentHealth;
        private float invulnerableUntil;
        private bool isDead;
        private PlayerController playerController;

        public event Action Damaged;
        public event Action Died;

        public int CurrentHealth => currentHealth;
        public int MaxHealth => maxHealth;
        public bool IsDead => isDead;
        public float InvulnerabilityDuration => invulnerabilityDuration;

        private void Awake()
        {
            currentHealth = Mathf.Max(maxHealth, 1);
            playerController = GetComponent<PlayerController>();
        }

        public void TakeContactDamage()
        {
            TakeDamage(contactDamage);
        }

        public void TakeDamage(int damage)
        {
            if (isDead || damage <= 0 || Time.time < invulnerableUntil)
                return;

            currentHealth = Mathf.Max(currentHealth - damage, 0);
            invulnerableUntil = Time.time + invulnerabilityDuration;
            Damaged?.Invoke();

            if (currentHealth == 0)
                Die();
        }

        private void Die()
        {
            if (isDead)
                return;

            isDead = true;
            if (playerController != null)
                playerController.enabled = false;

            Died?.Invoke();
            Debug.Log("Player defeated.", this);
        }
    }
}
