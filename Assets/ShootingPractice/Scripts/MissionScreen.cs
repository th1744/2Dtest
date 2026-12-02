using UnityEngine;
using UnityEngine.InputSystem;

namespace ShootingPractice
{
    public class MissionScreen : MonoBehaviour
    {
        [SerializeField] private ShootingMission mission;
        [SerializeField] private Sprite backgroundGrid;
        [SerializeField] private Sprite fadeBlack;
        [SerializeField] private Sprite playerShip;
        [SerializeField] private Sprite bossShip;
        [SerializeField] private Sprite joyPad;
        [SerializeField] private Sprite buttonBase;
        [SerializeField] private Sprite buttonA;
        [SerializeField] private Sprite buttonB;
        [SerializeField] private Sprite life;

        private static readonly Color Navy = new Color32(8, 16, 33, 255);
        private static readonly Color Panel = new Color32(15, 29, 51, 245);
        private static readonly Color Ice = new Color32(238, 249, 255, 255);
        private static readonly Color Muted = new Color32(178, 199, 217, 255);
        private static readonly Color Cyan = new Color32(111, 237, 241, 255);
        private static readonly Color Amber = new Color32(255, 194, 109, 255);
        private Font koreanFont;
        private GUIStyle labels;
        private GUIStyle action;

        private float Scale => Mathf.Min(Screen.height / 720f, Screen.width / 360f);
        private float Width => Screen.width / Scale;
        private float Height => Screen.height / Scale;
        private bool HasTouch => Touchscreen.current != null;
        private Rect Card => new Rect((Width - Mathf.Min(Width - 36f, 500f)) * 0.5f, (Height - 536f) * 0.5f,
            Mathf.Min(Width - 36f, 500f), 536f);
        private Rect PrimaryButton => new Rect(Card.x + 28f, Card.y + 438f, Card.width - 56f, 48f);
        private Rect Stick => new Rect(20f, Height - 134f, 106f, 106f);
        private Rect Fire => new Rect(Width - 94f, Height - 105f, 72f, 72f);
        private Rect Bomb => new Rect(Width - 158f, Height - 151f, 58f, 58f);

        private void Awake()
        {
            koreanFont = Font.CreateDynamicFontFromOSFont(
                new[] { "Malgun Gothic", "Noto Sans CJK KR", "Noto Sans KR", "Apple SD Gothic Neo", "sans-serif" }, 20);
        }

        private void OnDestroy()
        {
            if (koreanFont != null)
                Destroy(koreanFont);
        }

        private void Update()
        {
            Vector2 move = Vector2.zero;
            bool fire = false;
            Touchscreen screen = Touchscreen.current;
            if (screen != null)
            {
                foreach (var touch in screen.touches)
                {
                    if (!touch.press.isPressed)
                        continue;

                    Vector2 start = ToScreenPoint(touch.startPosition.ReadValue());
                    Vector2 current = ToScreenPoint(touch.position.ReadValue());
                    if (mission.AcceptsInput)
                    {
                        if (Stick.Contains(start))
                        {
                            Vector2 offset = current - Stick.center;
                            move = Vector2.ClampMagnitude(new Vector2(offset.x, -offset.y) / 44f, 1f);
                        }
                        if (Fire.Contains(start))
                            fire = true;
                        if (Bomb.Contains(start) && touch.press.wasPressedThisFrame)
                            mission.DetonateBomb();
                    }
                    else if (touch.press.wasPressedThisFrame && PrimaryButton.Contains(current))
                    {
                        if (mission.Phase == MissionPhase.Title)
                            mission.Launch();
                        else if (mission.Phase == MissionPhase.Result)
                            mission.Restart();
                    }
                }
            }
            mission.SetTouchInput(move, fire);
        }

        private Vector2 ToScreenPoint(Vector2 point) =>
            new Vector2(point.x / Scale, (Screen.height - point.y) / Scale);

        private void OnGUI()
        {
            Matrix4x4 previous = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(Scale, Scale, 1f));
            if (labels == null)
            {
                labels = new GUIStyle(GUI.skin.label) { wordWrap = true };
                action = new GUIStyle(GUI.skin.button) { fontSize = 19, fontStyle = FontStyle.Bold };
                if (koreanFont != null)
                    labels.font = action.font = koreanFont;
            }

            switch (mission.Phase)
            {
                case MissionPhase.Title:
                    DrawTitle();
                    break;
                case MissionPhase.Launching:
                    DrawHud();
                    DrawFade(mission.Fade);
                    break;
                case MissionPhase.Combat:
                    DrawHud();
                    if (HasTouch && mission.AcceptsInput)
                        DrawTouchControls();
                    break;
                case MissionPhase.Result:
                    DrawResult();
                    break;
            }
            GUI.matrix = previous;
        }

        private void DrawTitle()
        {
            DrawBackdrop();
            Rect card = Card;
            DrawTexture(new Rect(card.center.x - 94f, card.y + 25f, 188f, 112f), bossShip,
                new Color(0.67f, 0.85f, 1f, 0.55f));
            DrawTexture(new Rect(card.center.x - 29f, card.y + 98f, 58f, 58f), playerShip, Color.white);
            Center(card, 168f, 52f, "새벽 방어선", 42, Ice, true);
            Center(card, 221f, 22f, "DAWN DEFENSE", 14, Cyan, true);
            Center(card, 259f, 121f,
                "새벽 직전, 궤도 방어망이 무너졌다. 적 기함 ‘노크턴’이 지상 도시의 대피 통로를 향해 내려온다. 마지막 요격기에 올라 적 편대를 돌파하고, 기함을 격추해 시민들의 탈출로를 지켜라.",
                17, Ice);
            Center(card, 383f, 42f, "WASD 이동  ·  Space 발사  ·  X 폭탄", 14, Muted);
            if (GUI.Button(PrimaryButton, "출격", action))
                mission.Launch();
            Center(card, 490f, 26f, "Enter 또는 버튼을 눌러 시작", 13, Muted);
        }

        private void DrawResult()
        {
            DrawBackdrop();
            Rect card = Card;
            DrawTexture(new Rect(card.center.x - 58f, card.y + 62f, 116f, 116f),
                mission.Victory ? playerShip : bossShip, Color.white);
            Center(card, 198f, 68f, mission.Victory ? "작전 성공" : "작전 실패", 38,
                mission.Victory ? Cyan : Amber, true);
            Center(card, 281f, 64f, mission.Victory ? "대피 통로를 확보했다." : "요격기가 격추되었다.", 18, Ice);
            Center(card, 359f, 48f, $"최종 점수  {mission.Score:N0}", 22, Ice, true);
            if (GUI.Button(PrimaryButton, "처음으로", action))
                mission.Restart();
        }

        private void DrawHud()
        {
            Rect panel = new Rect(14f, 14f, Mathf.Min(Width - 28f, 340f), 82f);
            Fill(panel, Panel);
            DrawTexture(new Rect(panel.x + 12f, panel.y + 10f, 22f, 22f), life, Color.white);
            Label(new Rect(panel.x + 41f, panel.y + 8f, panel.width - 52f, 24f),
                $"HP {mission.Health.CurrentHealth}/{mission.Health.MaxHealth}    점수 {mission.Score:N0}",
                15, Ice, TextAnchor.MiddleLeft, true);
            Meter(new Rect(panel.x + 12f, panel.y + 37f, panel.width - 24f, 5f),
                mission.Health.CurrentHealth / (float)Mathf.Max(1, mission.Health.MaxHealth), Cyan);
            Label(new Rect(panel.x + 12f, panel.y + 48f, panel.width - 24f, 24f),
                $"화력 {mission.PowerLevel}     폭탄 {mission.Bombs}", 14, Muted, TextAnchor.MiddleLeft);

            EnemyHealth boss = mission.BossHealth;
            Rect objective = new Rect(panel.x, panel.yMax + 9f, panel.width, 40f);
            Fill(objective, Panel);
            string status = boss != null ? "적 기함  노크턴"
                : mission.AcceptsInput ? $"적 기함 접근  {Mathf.CeilToInt(mission.SecondsToBoss)}초"
                : mission.Phase == MissionPhase.Launching ? "출격 준비" : "작전 종료";
            Label(new Rect(objective.x + 12f, objective.y, objective.width - 24f, 29f),
                status, 14, Amber, TextAnchor.MiddleLeft, true);
            if (boss != null)
                Meter(new Rect(objective.x + 12f, objective.y + 30f, objective.width - 24f, 4f),
                    boss.CurrentHealth / (float)Mathf.Max(1, boss.MaxHealth), Amber);
        }

        private void DrawTouchControls()
        {
            DrawTexture(Stick, joyPad, new Color(1f, 1f, 1f, 0.72f));
            DrawTexture(Fire, buttonBase, Color.white);
            DrawTexture(Bomb, buttonBase, Color.white);
            DrawTexture(Fire, buttonA, Color.white);
            DrawTexture(Bomb, buttonB, mission.Bombs > 0 ? Color.white : new Color(1f, 1f, 1f, 0.35f));
        }

        private void DrawBackdrop()
        {
            Fill(new Rect(0f, 0f, Width, Height), Navy);
            DrawTexture(new Rect(0f, 0f, Width, Height), backgroundGrid,
                new Color(0.44f, 0.78f, 0.94f, 0.28f), ScaleMode.ScaleAndCrop);
            Fill(Card, Panel);
            Fill(new Rect(Card.x, Card.y, Card.width, 2f), Cyan);
        }

        private void DrawFade(float opacity)
        {
            Rect screen = new Rect(0f, 0f, Width, Height);
            Color tint = new Color(1f, 1f, 1f, Mathf.Clamp01(opacity));
            if (fadeBlack != null)
                DrawTexture(screen, fadeBlack, tint, ScaleMode.StretchToFill);
            else
                Fill(screen, new Color(0f, 0f, 0f, tint.a));
        }

        private void Center(Rect card, float y, float height, string value, int size, Color color, bool bold = false)
        {
            Label(new Rect(card.x + 28f, card.y + y, card.width - 56f, height),
                value, size, color, TextAnchor.MiddleCenter, bold);
        }

        private void Label(Rect rect, string value, int size, Color color, TextAnchor alignment, bool bold = false)
        {
            labels.fontSize = size;
            labels.normal.textColor = color;
            labels.alignment = alignment;
            labels.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            GUI.Label(rect, value, labels);
        }

        private static void Meter(Rect rect, float ratio, Color color)
        {
            Fill(rect, Navy);
            rect.width *= Mathf.Clamp01(ratio);
            Fill(rect, color);
        }

        private static void Fill(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }

        private static void DrawTexture(Rect rect, Sprite sprite, Color tint, ScaleMode scaleMode = ScaleMode.ScaleToFit)
        {
            if (sprite == null)
                return;

            Rect source = sprite.textureRect;
            Texture2D texture = sprite.texture;
            if (source.width == texture.width && source.height == texture.height)
            {
                Color previous = GUI.color;
                GUI.color = tint;
                GUI.DrawTexture(rect, texture, scaleMode);
                GUI.color = previous;
                return;
            }

            float scale = Mathf.Min(rect.width / source.width, rect.height / source.height);
            Vector2 size = source.size * scale;
            Rect destination = new Rect(rect.center - size * 0.5f, size);
            Rect uv = new Rect(source.x / texture.width, source.y / texture.height,
                source.width / texture.width, source.height / texture.height);
            Color old = GUI.color;
            GUI.color = tint;
            GUI.DrawTextureWithTexCoords(destination, texture, uv);
            GUI.color = old;
        }
    }
}
