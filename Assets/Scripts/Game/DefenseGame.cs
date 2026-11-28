using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace FoodTowerDefense
{
    [RequireComponent(typeof(WaveDirector))]
    public sealed class DefenseGame : MonoBehaviour
    {
        [SerializeField] private Camera boardCamera;
        [SerializeField] private Tower pizzaPrefab;
        [SerializeField] private Tower burgerPrefab;
        [SerializeField] private Tower tacoPrefab;

        private Board board;
        private WaveDirector waves;
        private Tower[] towerPrefabs;
        private Sprite[] towerSprites;
        private Rect boardViewport;
        private int selection;
        private int currency = 130;
        private int baseHealth = 12;
        private string message = "Choose a tower and tap a green tile.";

        private bool Lost => baseHealth == 0;
        private bool Won => !Lost && waves.Wave == waves.TotalWaves && !waves.InProgress;

        private void Awake()
        {
#if UNITY_ANDROID || UNITY_IOS
            Screen.orientation = ScreenOrientation.Portrait;
#endif
            waves = GetComponent<WaveDirector>();
            board = new Board(transform);
            towerPrefabs = new[] { pizzaPrefab, burgerPrefab, tacoPrefab };
            towerSprites = new[] { BoardArt.Pizza, BoardArt.Burger, BoardArt.Taco };
        }

        private void Update()
        {
            FrameBoard();
            var touch = Touchscreen.current?.primaryTouch;
            if (touch != null && touch.press.wasPressedThisFrame)
            {
                HandlePress(touch.position.ReadValue());
                return;
            }

            Mouse mouse = Mouse.current;
            if ((touch == null || !touch.press.isPressed) && mouse != null && mouse.leftButton.wasPressedThisFrame)
                HandlePress(mouse.position.ReadValue());
        }

        private void HandlePress(Vector2 screenPoint)
        {
            Rect safe = Screen.safeArea;
            if (!safe.Contains(screenPoint))
                return;

            var hud = new HudLayout(safe, towerPrefabs.Length);
            Vector2 hudPoint = new Vector2(screenPoint.x - safe.xMin, safe.yMax - screenPoint.y) / hud.Scale;
            if (hud.WaveButton.Contains(hudPoint))
            {
                if (Lost || Won)
                    SceneManager.LoadScene(gameObject.scene.buildIndex);
                else if (!waves.InProgress)
                    waves.BeginNextWave(ResolveEnemy);
                return;
            }

            if (Lost || Won)
                return;

            for (int i = 0; i < towerPrefabs.Length; i++)
            {
                if (hud.TowerButton(i).Contains(hudPoint))
                {
                    selection = i;
                    message = $"Tap a green tile to build {towerPrefabs[i].Stats.DisplayName}.";
                    return;
                }
            }

            TryBuild(screenPoint);
        }

        private void FrameBoard()
        {
            Rect safe = Screen.safeArea;
            float header = safe.height * 0.18f;
            float footer = safe.height * 0.23f;
            var viewport = new Rect(safe.x, safe.y + footer, safe.width, safe.height - header - footer);
            if (viewport == boardViewport || viewport.width <= 0 || viewport.height <= 0)
                return;

            boardViewport = viewport;
            boardCamera.pixelRect = viewport;
            boardCamera.aspect = viewport.width / viewport.height;
            boardCamera.orthographicSize = Mathf.Max(4.3f, 5.65f / boardCamera.aspect);
        }

        private void TryBuild(Vector2 screenPoint)
        {
            if (!boardViewport.Contains(screenPoint))
                return;

            var viewportPoint = new Vector3((screenPoint.x - boardViewport.x) / boardViewport.width,
                (screenPoint.y - boardViewport.y) / boardViewport.height, -boardCamera.transform.position.z);
            Vector2Int cell = Board.CellAt(boardCamera.ViewportToWorldPoint(viewportPoint));
            if (!board.CanBuild(cell))
            {
                message = "Choose an empty green tile.";
                return;
            }

            Tower prefab = towerPrefabs[selection];
            if (currency < prefab.Stats.Cost)
            {
                message = "Not enough coins.";
                return;
            }

            Tower tower = Instantiate(prefab, Board.Center(cell), Quaternion.identity, transform);
            tower.Arm(waves.ActiveEnemies, towerSprites[selection]);
            board.Occupy(cell);
            currency -= prefab.Stats.Cost;
            message = $"{prefab.Stats.DisplayName} placed.";
        }

        private void ResolveEnemy(Enemy enemy, bool defeated)
        {
            if (defeated)
            {
                currency += enemy.Reward;
                return;
            }

            baseHealth = Mathf.Max(0, baseHealth - enemy.BaseDamage);
            if (Lost)
                waves.StopBattle();
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint)
                return;

            Rect safe = Screen.safeArea;
            if (safe.width <= 0 || safe.height <= 0)
                return;

            // Input System positions have a bottom-left origin. IMGUI draws from the top left.
            var hud = new HudLayout(safe, towerPrefabs.Length);
            Matrix4x4 previousMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3(safe.x, Screen.height - safe.yMax, 0f),
                Quaternion.identity, new Vector3(hud.Scale, hud.Scale, 1f));
            DrawHud(hud);
            GUI.matrix = previousMatrix;
        }

        private void DrawHud(HudLayout hud)
        {
            GUI.Box(new Rect(8, 6, hud.Width - 16, 84), "FOOD TOWER DEFENSE");
            var statusStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(8, 34, hud.Width - 16, 22),
                $"Coins {currency}     Base {baseHealth}     Wave {waves.Wave}/{waves.TotalWaves}", statusStyle);
            GUI.Label(new Rect(8, 59, hud.Width - 16, 22), message, statusStyle);
            GUI.Box(hud.Footer, GUIContent.none);

            Color previousColor = GUI.color;
            for (int i = 0; i < towerPrefabs.Length; i++)
            {
                TowerStats stats = towerPrefabs[i].Stats;
                GUI.color = Lost || Won ? Color.gray : selection == i ? new Color(1f, 0.85f, 0.5f) : previousColor;
                GUI.Label(hud.TowerButton(i), $"{stats.DisplayName}\n{stats.Cost} coins", GUI.skin.button);
            }

            string waveLabel;
            if (Lost)
                waveLabel = "Base lost  |  Play again";
            else if (Won)
                waveLabel = "Five waves cleared  |  Play again";
            else
                waveLabel = waves.InProgress ? "Wave in progress" : $"Start wave {waves.Wave + 1}";

            GUI.color = waves.InProgress ? Color.gray : previousColor;
            GUI.Label(hud.WaveButton, waveLabel, GUI.skin.button);
            GUI.color = previousColor;
        }

        private readonly struct HudLayout
        {
            private readonly float footerY;
            private readonly float towerButtonWidth;

            public float Scale { get; }
            public float Width { get; }
            public Rect Footer => new Rect(8, footerY, Width - 16, 112);
            public Rect WaveButton => new Rect(14, footerY + 60, Width - 28, 42);

            public HudLayout(Rect safe, int towerCount)
            {
                Scale = Mathf.Min(safe.width / 360f, safe.height / 580f);
                Width = safe.width / Scale;
                footerY = safe.height / Scale - 118;
                towerButtonWidth = (Width - 40) / towerCount;
            }

            public Rect TowerButton(int index) =>
                new Rect(14 + index * (towerButtonWidth + 6), footerY + 9, towerButtonWidth, 44);
        }
    }
}
