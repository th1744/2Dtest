using UnityEngine;

namespace ShootingPractice
{
    public class EnemyB : EnemyBase
    {
        [SerializeField, Min(0f)] private float horizontalAmplitude = 1.5f;
        [SerializeField, Min(0.1f)] private float horizontalPeriod = 2f;

        private float startingX;
        private float elapsedTime;

        protected override void OnMovementInitialized()
        {
            startingX = transform.position.x;
        }

        protected override void Move()
        {
            elapsedTime += Time.deltaTime;
            float period = Mathf.Max(horizontalPeriod, 0.1f);
            float xPosition = startingX + Mathf.Sin(elapsedTime * Mathf.PI * 2f / period) * horizontalAmplitude;
            Vector3 position = transform.position;
            position.x = ClampToCameraX(xPosition);
            position.y -= moveSpeed * Time.deltaTime;
            transform.position = position;
        }
    }
}
