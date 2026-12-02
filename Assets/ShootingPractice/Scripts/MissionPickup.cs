using UnityEngine;

namespace ShootingPractice
{
    public enum PickupKind { Power, Bomb, Coin, Follower }

    [RequireComponent(typeof(SpriteRenderer))]
    public class MissionPickup : MonoBehaviour
    {
        private Sprite[] frames;
        private SpriteRenderer icon;
        private float age;

        public PickupKind Kind { get; private set; }

        public void Initialize(PickupKind kind, Sprite[] animation)
        {
            Kind = kind;
            frames = animation;
            icon = GetComponent<SpriteRenderer>();
            icon.sortingOrder = 4;
            icon.sprite = frames[0];
        }

        public void Advance(float deltaTime)
        {
            age += deltaTime;
            transform.position += Vector3.down * (1.25f * deltaTime);
            icon.sprite = frames[(int)(age * 10f) % frames.Length];
        }
    }
}
