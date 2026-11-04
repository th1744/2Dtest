using UnityEngine;

namespace ShootingPractice
{
    public class BackgroundScroller : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private Sprite topSprite;
        [SerializeField] private Sprite middleSprite;
        [SerializeField] private Sprite bottomSprite;
        [SerializeField, Min(0f)] private float scrollSpeed = 1.5f;
        [SerializeField, Min(0.1f)] private float segmentHeight = 12f;

        private const float SegmentWidth = 6f;
        private Transform[] segments;

        private void Awake()
        {
            if (targetCamera == null)
                targetCamera = Camera.main;

            if (targetCamera == null || !targetCamera.orthographic
                || topSprite == null || middleSprite == null || bottomSprite == null)
            {
                Debug.LogError("BackgroundScroller requires an orthographic camera and all three BE4 background sprites.", this);
                enabled = false;
                return;
            }

            CreateSegments();
        }

        private void Update()
        {
            if (segments == null || segments.Length == 0)
                return;

            float movement = scrollSpeed * Time.deltaTime;
            for (int i = 0; i < segments.Length; i++)
            {
                Vector3 position = segments[i].position;
                position.y -= movement;
                segments[i].position = position;
            }

            float cameraBottom = targetCamera.transform.position.y - targetCamera.orthographicSize;
            for (int i = 0; i < segments.Length; i++)
            {
                while (segments[i].position.y + segmentHeight * 0.5f <= cameraBottom)
                {
                    float highestY = segments[0].position.y;
                    for (int j = 1; j < segments.Length; j++)
                        highestY = Mathf.Max(highestY, segments[j].position.y);

                    Vector3 position = segments[i].position;
                    position.y = highestY + segmentHeight;
                    segments[i].position = position;
                }
            }
        }

        private void CreateSegments()
        {
            segments = new Transform[3];
            float halfHeight = targetCamera.orthographicSize;
            float widthScale = targetCamera.orthographicSize * 2f * targetCamera.aspect / SegmentWidth;

            for (int i = 0; i < segments.Length; i++)
            {
                GameObject segment = new GameObject("BackgroundSegment_" + i);
                segment.transform.SetParent(transform, false);
                segment.transform.localPosition = new Vector3(0f, (i - 1) * segmentHeight, 0f);
                segment.transform.localScale = new Vector3(widthScale, 1f, 1f);
                segments[i] = segment.transform;

                AddLayer(segment.transform, "Top", topSprite, -1);
                AddLayer(segment.transform, "Middle", middleSprite, -2);
                AddLayer(segment.transform, "Bottom", bottomSprite, -3);
            }
        }

        private static void AddLayer(Transform parent, string layerName, Sprite sprite, int sortingOrder)
        {
            GameObject layer = new GameObject(layerName);
            layer.transform.SetParent(parent, false);
            SpriteRenderer renderer = layer.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;
        }
    }
}
