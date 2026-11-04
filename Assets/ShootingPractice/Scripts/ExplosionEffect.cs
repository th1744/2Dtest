using UnityEngine;

namespace ShootingPractice
{
    public class ExplosionEffect : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite[] frames = new Sprite[6];
        [SerializeField, Min(0.01f)] private float frameDuration = 0.08f;

        private int frameIndex;
        private float frameTimer;

        private void Awake()
        {
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();

            if (frames == null || frames.Length == 0 || spriteRenderer == null)
            {
                Destroy(gameObject);
                return;
            }

            spriteRenderer.sprite = frames[0];
        }

        private void Update()
        {
            frameTimer += Time.deltaTime;
            float duration = Mathf.Max(frameDuration, 0.01f);

            while (frameTimer >= duration)
            {
                frameTimer -= duration;
                frameIndex++;
                if (frameIndex >= frames.Length)
                {
                    Destroy(gameObject);
                    return;
                }

                spriteRenderer.sprite = frames[frameIndex];
            }
        }
    }
}
