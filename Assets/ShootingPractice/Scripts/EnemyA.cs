using UnityEngine;

namespace ShootingPractice
{
    public class EnemyA : EnemyBase
    {
        protected override void Move()
        {
            transform.position += Vector3.down * moveSpeed * Time.deltaTime;
        }
    }
}
