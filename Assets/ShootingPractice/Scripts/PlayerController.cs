using UnityEngine;
using UnityEngine.InputSystem;

namespace ShootingPractice
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private Transform muzzleCenter;
        [SerializeField] private Bullet bulletPrefab;
        [SerializeField] private Camera movementCamera;
        [SerializeField] private SpriteRenderer playerSpriteRenderer;
        [SerializeField] private Sprite[] centerFrames = new Sprite[4];
        [SerializeField] private Sprite[] leftFrames = new Sprite[4];
        [SerializeField] private Sprite[] rightFrames = new Sprite[4];
        [SerializeField, Min(0.01f)] private float animationFrameDuration = 0.12f;

        private const float DirectionDeadZone = 0.01f;
        private float animationTimer;
        private int animationFrame;
        private int animationDirection;
        private float nextTouchShot;
        private Transform follower;
        private Sprite powerBullet;
        private Sprite followerBullet;

        public Vector2 TouchMovement { get; set; }
        public bool TouchFire { get; set; }
        public int PowerLevel { get; private set; }

        public void UpgradeWeapon(Sprite sprite)
        {
            powerBullet = sprite;
            PowerLevel = Mathf.Min(PowerLevel + 1, 3);
        }

        public void AttachFollower(Transform drone, Sprite sprite)
        {
            follower = drone;
            followerBullet = sprite;
        }

        private void Update()
        {
            Vector2 moveDirection = TouchMovement;
            Keyboard keyboard = Keyboard.current;
            bool keyboardShot = false;

            if (keyboard != null)
            {
                if (keyboard.wKey.isPressed)
                    moveDirection.y += 1f;
                if (keyboard.sKey.isPressed)
                    moveDirection.y -= 1f;
                if (keyboard.aKey.isPressed)
                    moveDirection.x -= 1f;
                if (keyboard.dKey.isPressed)
                    moveDirection.x += 1f;

                keyboardShot = keyboard.spaceKey.wasPressedThisFrame;
            }

            if (Time.timeScale > 0f && (keyboardShot || (TouchFire && Time.time >= nextTouchShot)))
            {
                Shoot();
                nextTouchShot = Time.time + 0.16f;
            }

            moveDirection = Vector2.ClampMagnitude(moveDirection, 1f);
            transform.position += (Vector3)(moveDirection * moveSpeed * Time.deltaTime);

            ClampToCamera();
            UpdateSpriteAnimation(moveDirection.x);
        }

        private void Shoot()
        {
            if (muzzleCenter == null || bulletPrefab == null)
                return;

            for (int i = 0; i < 3; i++)
            {
                Vector3 spawnPosition = muzzleCenter.position + Vector3.up * (0.3f * i);
                Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);
            }

            for (int i = 0; i < PowerLevel; i++)
            {
                float angle = (i - (PowerLevel - 1) * 0.5f) * 16f;
                Bullet shot = Instantiate(bulletPrefab, muzzleCenter.position, Quaternion.identity);
                shot.Configure(Quaternion.Euler(0f, 0f, angle) * Vector2.up, powerBullet);
            }

            if (follower != null)
            {
                Bullet shot = Instantiate(bulletPrefab, follower.position, Quaternion.identity);
                shot.Configure(Vector2.up, followerBullet, true);
            }
        }

        private void ClampToCamera()
        {
            if (movementCamera == null)
                movementCamera = Camera.main;

            if (movementCamera == null || !movementCamera.orthographic || playerSpriteRenderer == null)
                return;

            Vector3 cameraPosition = movementCamera.transform.position;
            Vector3 halfSpriteSize = playerSpriteRenderer.bounds.extents;
            float halfHeight = movementCamera.orthographicSize;
            float halfWidth = halfHeight * movementCamera.aspect;

            float minX = cameraPosition.x - halfWidth + halfSpriteSize.x;
            float maxX = cameraPosition.x + halfWidth - halfSpriteSize.x;
            float minY = cameraPosition.y - halfHeight + halfSpriteSize.y;
            float maxY = cameraPosition.y + halfHeight - halfSpriteSize.y;

            Vector3 position = transform.position;
            position.x = minX <= maxX ? Mathf.Clamp(position.x, minX, maxX) : cameraPosition.x;
            position.y = minY <= maxY ? Mathf.Clamp(position.y, minY, maxY) : cameraPosition.y;
            transform.position = position;
        }

        private void UpdateSpriteAnimation(float horizontalInput)
        {
            if (playerSpriteRenderer == null)
                return;

            int direction = horizontalInput < -DirectionDeadZone ? -1
                : horizontalInput > DirectionDeadZone ? 1
                : 0;

            if (direction != animationDirection)
            {
                animationDirection = direction;
                animationFrame = 0;
                animationTimer = 0f;
            }

            Sprite[] frames = direction < 0 ? leftFrames : direction > 0 ? rightFrames : centerFrames;
            if (frames == null || frames.Length == 0)
                return;

            animationTimer += Time.deltaTime;
            float frameDuration = Mathf.Max(animationFrameDuration, 0.01f);
            while (animationTimer >= frameDuration)
            {
                animationTimer -= frameDuration;
                animationFrame = (animationFrame + 1) % frames.Length;
            }

            if (frames[animationFrame] != null)
                playerSpriteRenderer.sprite = frames[animationFrame];
        }
    }
}
