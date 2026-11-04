using UnityEngine;

namespace ShootingPractice
{
    public class EnemyHitFeedback : MonoBehaviour
    {
        [SerializeField] private Sprite hitSprite;
        [SerializeField, Min(0.01f)] private float hitDuration = 0.1f;

        private EnemyHealth enemyHealth;
        private SpriteRenderer spriteRenderer;
        private Sprite originalSprite;
        private float restoreAt;
        private bool showingHitSprite;

        private void Awake()
        {
            enemyHealth = GetComponent<EnemyHealth>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
                originalSprite = spriteRenderer.sprite;
        }

        private void OnEnable()
        {
            if (enemyHealth != null)
                enemyHealth.Damaged += ShowHitSprite;
        }

        private void OnDisable()
        {
            if (enemyHealth != null)
                enemyHealth.Damaged -= ShowHitSprite;
            RestoreSprite();
        }

        private void Update()
        {
            if (showingHitSprite && Time.time >= restoreAt)
                RestoreSprite();
        }

        private void ShowHitSprite()
        {
            if (spriteRenderer == null || hitSprite == null)
                return;

            spriteRenderer.sprite = hitSprite;
            restoreAt = Time.time + hitDuration;
            showingHitSprite = true;
        }

        private void RestoreSprite()
        {
            showingHitSprite = false;
            if (spriteRenderer != null && originalSprite != null)
                spriteRenderer.sprite = originalSprite;
        }
    }
}
