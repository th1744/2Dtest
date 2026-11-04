using UnityEngine;

namespace ShootingPractice
{
    public class PlayerHitFeedback : MonoBehaviour
    {
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField, Min(0.01f)] private float redFlashDuration = 0.12f;
        [SerializeField, Min(0.01f)] private float blinkInterval = 0.1f;
        [SerializeField, Range(0f, 1f)] private float blinkAlpha = 0.2f;

        private Color originalColor;
        private float redUntil;
        private float invulnerableUntil;
        private bool flashing;

        private void Awake()
        {
            if (playerHealth == null)
                playerHealth = GetComponent<PlayerHealth>();
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
                originalColor = spriteRenderer.color;
        }

        private void OnEnable()
        {
            if (playerHealth == null)
                playerHealth = GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.Damaged += HandleDamaged;
                playerHealth.Died += RestoreColor;
            }
        }

        private void OnDisable()
        {
            if (playerHealth != null)
            {
                playerHealth.Damaged -= HandleDamaged;
                playerHealth.Died -= RestoreColor;
            }
            RestoreColor();
        }

        private void Update()
        {
            if (!flashing || spriteRenderer == null)
                return;

            if (playerHealth == null || playerHealth.IsDead || Time.time >= invulnerableUntil)
            {
                RestoreColor();
                return;
            }

            if (Time.time < redUntil)
            {
                spriteRenderer.color = new Color(1f, 0.25f, 0.25f, originalColor.a);
                return;
            }

            float interval = Mathf.Max(blinkInterval, 0.01f);
            bool visible = Mathf.FloorToInt((Time.time - redUntil) / interval) % 2 == 0;
            spriteRenderer.color = visible
                ? originalColor
                : new Color(originalColor.r, originalColor.g, originalColor.b, blinkAlpha);
        }

        private void HandleDamaged()
        {
            redUntil = Time.time + redFlashDuration;
            invulnerableUntil = Time.time + (playerHealth != null ? playerHealth.InvulnerabilityDuration : 1f);
            flashing = true;
        }

        private void RestoreColor()
        {
            flashing = false;
            if (spriteRenderer != null)
                spriteRenderer.color = originalColor;
        }
    }
}
