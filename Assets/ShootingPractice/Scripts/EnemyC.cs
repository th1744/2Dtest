using UnityEngine;

namespace ShootingPractice
{
    public class EnemyC : EnemyBase
    {
        private Vector2 movementDirection = Vector2.down;

        protected override void OnMovementInitialized()
        {
            if (playerTransform == null)
            {
                movementDirection = Vector2.down;
                return;
            }

            Vector2 directionToPlayer = (Vector2)playerTransform.position - (Vector2)transform.position;
            movementDirection = directionToPlayer.sqrMagnitude > 0.0001f
                ? directionToPlayer.normalized
                : Vector2.down;
        }

        protected override void Move()
        {
            transform.position += (Vector3)(movementDirection * moveSpeed * Time.deltaTime);
        }
    }
}
