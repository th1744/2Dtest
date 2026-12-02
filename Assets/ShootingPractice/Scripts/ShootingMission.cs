using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace ShootingPractice
{
    public enum MissionPhase { Title, Launching, Combat, Result }

    public class ShootingMission : MonoBehaviour
    {
        [SerializeField] private Camera playCamera;
        [SerializeField] private PlayerController player;
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private BossController bossPrefab;
        [SerializeField] private ExplosionEffect bombEffect;
        [SerializeField] private Sprite[] powerFrames;
        [SerializeField] private Sprite[] bombFrames;
        [SerializeField] private Sprite[] coinFrames;
        [SerializeField] private Sprite followerSprite;
        [SerializeField] private Sprite powerBullet;
        [SerializeField] private Sprite followerBullet;
        [SerializeField, Min(1f)] private float bossArrival = 45f;

        private readonly List<MissionPickup> pickups = new List<MissionPickup>();
        private EnemyHealth bossHealth;
        private int defeats;
        private float elapsed;
        private float launchTime;
        private float resultTime;
        private bool finishing;
        private bool reloading;
        private bool bossArrived;

        public MissionPhase Phase { get; private set; }
        public bool Victory { get; private set; }
        public int Score { get; private set; }
        public int Bombs { get; private set; } = 1;
        public PlayerHealth Health => playerHealth;
        public EnemyHealth BossHealth => bossHealth;
        public int PowerLevel => player.PowerLevel;
        public float SecondsToBoss => Mathf.Max(0f, bossArrival - elapsed);
        public bool AcceptsInput => Phase == MissionPhase.Combat && !finishing;
        public float Fade => Phase == MissionPhase.Launching ? Mathf.Sin(Mathf.PI * launchTime / 0.7f) : 0f;

        private void Awake()
        {
            player.enabled = false;
            spawner.enabled = false;
            playerHealth.Died += OnPlayerDefeated;
            spawner.EnemyDefeated += OnEnemyDefeated;
        }

        private void OnDestroy()
        {
            if (playerHealth != null)
                playerHealth.Died -= OnPlayerDefeated;
            if (spawner != null)
                spawner.EnemyDefeated -= OnEnemyDefeated;
            if (bossHealth != null)
                bossHealth.Defeated -= OnBossDefeated;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (Phase == MissionPhase.Title && keyboard != null && keyboard.enterKey.wasPressedThisFrame)
                Launch();
            if (Phase == MissionPhase.Result && keyboard != null && keyboard.enterKey.wasPressedThisFrame)
                Restart();

            if (Phase == MissionPhase.Launching)
            {
                launchTime += Time.unscaledDeltaTime;
                if (launchTime >= 0.7f)
                {
                    Phase = MissionPhase.Combat;
                    player.enabled = true;
                    spawner.enabled = true;
                }
                return;
            }

            if (finishing)
            {
                if (Time.unscaledTime >= resultTime)
                    Phase = MissionPhase.Result;
                return;
            }

            if (Phase != MissionPhase.Combat)
                return;

            elapsed += Time.deltaTime;
            if (!bossArrived && elapsed >= bossArrival)
                SpawnBoss();

            if (keyboard != null && keyboard.xKey.wasPressedThisFrame)
                DetonateBomb();

            UpdatePickups();
        }

        public void Launch()
        {
            if (Phase == MissionPhase.Title)
                Phase = MissionPhase.Launching;
        }

        public void Restart()
        {
            if (Phase != MissionPhase.Result || reloading)
                return;

            reloading = true;
            SceneManager.LoadScene(gameObject.scene.buildIndex);
        }

        public void SetTouchInput(Vector2 movement, bool fire)
        {
            player.TouchMovement = AcceptsInput ? movement : Vector2.zero;
            player.TouchFire = AcceptsInput && fire;
        }

        public void DetonateBomb()
        {
            if (!AcceptsInput || Bombs == 0)
                return;

            Bombs--;
            Vector3 position = playCamera.transform.position;
            position.z = 0f;
            Instantiate(bombEffect, position, Quaternion.identity);

            foreach (EnemyBullet bullet in FindObjectsByType<EnemyBullet>(FindObjectsSortMode.None))
            {
                if (bullet.gameObject.scene == gameObject.scene)
                    Destroy(bullet.gameObject);
            }

            foreach (EnemyHealth enemy in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
            {
                if (enemy.gameObject.scene == gameObject.scene)
                    enemy.TakeDamage(60);
            }
        }

        private void SpawnBoss()
        {
            bossArrived = true;
            spawner.enabled = false;
            Vector3 position = playCamera.transform.position;
            position.y += playCamera.orthographicSize * 0.76f;
            position.z = 0f;
            BossController boss = Instantiate(bossPrefab, position, Quaternion.identity);
            boss.Initialize(player.transform, playCamera);
            bossHealth = boss.GetComponent<EnemyHealth>();
            bossHealth.Defeated += OnBossDefeated;
        }

        private void OnBossDefeated(EnemyHealth enemy)
        {
            if (!AcceptsInput)
                return;

            Score += 1500;
            Finish(true);
        }

        private void OnPlayerDefeated() => Finish(false);

        private void Finish(bool victory)
        {
            if (!AcceptsInput)
                return;

            Victory = victory;
            finishing = true;
            resultTime = Time.unscaledTime + 0.55f;
            spawner.enabled = false;
            player.enabled = false;
            SetTouchInput(Vector2.zero, false);
        }

        private void OnEnemyDefeated(EnemyHealth enemy)
        {
            if (!AcceptsInput)
                return;

            Score += 100;
            PickupKind kind = (PickupKind)(defeats++ % 4);
            Sprite[] frames = kind switch
            {
                PickupKind.Power => powerFrames,
                PickupKind.Bomb => bombFrames,
                PickupKind.Coin => coinFrames,
                _ => new[] { followerSprite }
            };
            GameObject item = new GameObject(kind + " Pickup");
            item.transform.SetParent(transform);
            item.transform.position = enemy.transform.position;
            MissionPickup pickup = item.AddComponent<MissionPickup>();
            pickup.Initialize(kind, frames);
            pickups.Add(pickup);
        }

        private void UpdatePickups()
        {
            float bottom = playCamera.transform.position.y - playCamera.orthographicSize - 0.5f;
            for (int i = pickups.Count - 1; i >= 0; i--)
            {
                MissionPickup pickup = pickups[i];
                pickup.Advance(Time.deltaTime);
                bool collected = (pickup.transform.position - player.transform.position).sqrMagnitude <= 0.52f * 0.52f;
                if (!collected && pickup.transform.position.y >= bottom)
                    continue;

                if (collected)
                    Collect(pickup.Kind);
                pickups.RemoveAt(i);
                Destroy(pickup.gameObject);
            }
        }

        private void Collect(PickupKind kind)
        {
            switch (kind)
            {
                case PickupKind.Power:
                    player.UpgradeWeapon(powerBullet);
                    break;
                case PickupKind.Bomb:
                    Bombs = Mathf.Min(Bombs + 1, 3);
                    break;
                case PickupKind.Coin:
                    Score += 250;
                    break;
                case PickupKind.Follower:
                    if (player.transform.Find("Escort Drone") != null)
                    {
                        Score += 250;
                        break;
                    }
                    GameObject drone = new GameObject("Escort Drone");
                    drone.transform.SetParent(player.transform, false);
                    drone.transform.localPosition = new Vector3(0.48f, -0.2f, 0f);
                    SpriteRenderer renderer = drone.AddComponent<SpriteRenderer>();
                    renderer.sprite = followerSprite;
                    renderer.sortingOrder = 5;
                    player.AttachFollower(drone.transform, followerBullet);
                    break;
            }
        }
    }
}
