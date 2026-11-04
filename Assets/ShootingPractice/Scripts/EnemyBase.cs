using System;
using UnityEngine;

namespace ShootingPractice
{
    public class EnemyBase : MonoBehaviour
    {
        [SerializeField] protected float moveSpeed = 2f;

        protected SpriteRenderer spriteRenderer;
        protected Transform playerTransform;
        protected Camera cachedCamera;

        private bool movementInitialized;
        private bool contactHandled;

        public event Action<EnemyBase> Removed;
        public Transform TargetPlayer => playerTransform;
        public bool IsBeingRemoved { get; private set; }

        public void MarkForRemoval()
        {
            IsBeingRemoved = true;
        }

        protected virtual void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            cachedCamera = Camera.main;
        }

        protected virtual void Start()
        {
            if (!movementInitialized)
                Initialize(null, cachedCamera);
        }

        protected virtual void Update()
        {
            if (!movementInitialized)
                Initialize(null, cachedCamera);

            Move();
            RemoveIfOutsideCamera();
        }

        protected virtual void OnTriggerEnter2D(Collider2D other)
        {
            if (contactHandled)
                return;

            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
            if (playerHealth == null)
                return;

            contactHandled = true;
            MarkForRemoval();
            playerHealth.TakeContactDamage();
            Destroy(gameObject);
        }

        public void Initialize(Transform targetPlayer, Camera mainCamera)
        {
            if (targetPlayer != null)
                playerTransform = targetPlayer;
            if (mainCamera != null)
                cachedCamera = mainCamera;

            if (movementInitialized)
                return;

            movementInitialized = true;
            OnMovementInitialized();
        }

        protected virtual void OnMovementInitialized()
        {
        }

        protected virtual void Move()
        {
            transform.position += Vector3.down * moveSpeed * Time.deltaTime;
        }

        protected float ClampToCameraX(float xPosition)
        {
            if (cachedCamera == null || !cachedCamera.orthographic)
                return xPosition;

            float halfWidth = cachedCamera.orthographicSize * cachedCamera.aspect;
            float halfSpriteWidth = spriteRenderer != null ? spriteRenderer.bounds.extents.x : 0f;
            float minX = cachedCamera.transform.position.x - halfWidth + halfSpriteWidth;
            float maxX = cachedCamera.transform.position.x + halfWidth - halfSpriteWidth;
            return minX <= maxX ? Mathf.Clamp(xPosition, minX, maxX) : cachedCamera.transform.position.x;
        }

        private void RemoveIfOutsideCamera()
        {
            if (cachedCamera == null || !cachedCamera.orthographic)
                return;

            Bounds bounds = spriteRenderer != null ? spriteRenderer.bounds : new Bounds(transform.position, Vector3.zero);
            Vector3 cameraPosition = cachedCamera.transform.position;
            float halfHeight = cachedCamera.orthographicSize;
            float halfWidth = halfHeight * cachedCamera.aspect;

            bool outside = bounds.max.x < cameraPosition.x - halfWidth
                || bounds.min.x > cameraPosition.x + halfWidth
                || bounds.max.y < cameraPosition.y - halfHeight
                || bounds.min.y > cameraPosition.y + halfHeight;

            if (outside)
            {
                MarkForRemoval();
                Destroy(gameObject);
            }
        }

        protected virtual void OnDestroy()
        {
            Removed?.Invoke(this);
        }
    }
}
