using UnityEngine;

namespace ShootingPractice
{
    public class PlayerHealthDebugUI : MonoBehaviour
    {
        [SerializeField] private PlayerHealth playerHealth;

        private GUIStyle labelStyle;

        private void Awake()
        {
            if (playerHealth == null)
                playerHealth = GetComponent<PlayerHealth>();
        }

        private void OnGUI()
        {
            if (playerHealth == null)
                return;

            float scale = Mathf.Clamp(Screen.height / 720f, 0.75f, 2f);
            float margin = 14f * scale;
            float availableWidth = Mathf.Max(Screen.width - margin * 2f, 1f);
            float width = Mathf.Min(230f * scale, availableWidth);
            float height = 34f * scale;
            Rect panel = new Rect(margin, margin, width, height);
            GUI.Box(panel, GUIContent.none);

            if (labelStyle == null)
            {
                labelStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = Mathf.RoundToInt(16f * scale),
                    alignment = TextAnchor.MiddleLeft,
                    clipping = TextClipping.Clip
                };
            }
            labelStyle.fontSize = Mathf.RoundToInt(16f * scale);

            Rect label = new Rect(panel.x + 10f * scale, panel.y, panel.width - 20f * scale, panel.height);
            GUI.Label(label, $"Player HP: {playerHealth.CurrentHealth} / {playerHealth.MaxHealth}", labelStyle);
        }
    }
}
