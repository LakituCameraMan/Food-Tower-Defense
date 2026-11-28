using UnityEngine;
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
            if (Lost || Won)
                return;

            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                    TryBuild(touch.position);
            }
            else if (Input.touchCount == 0 && Input.GetMouseButtonDown(0))
            {
                TryBuild(Input.mousePosition);
            }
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
            Rect safe = Screen.safeArea;
            if (safe.width <= 0 || safe.height <= 0)
                return;

            // IMGUI uses a top-left origin, while safeArea uses a bottom-left origin.
            float scale = Mathf.Min(safe.width / 360f, safe.height / 580f);
            Matrix4x4 previousMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3(safe.x, Screen.height - safe.yMax, 0f),
                Quaternion.identity, new Vector3(scale, scale, 1f));
            DrawHud(safe.width / scale, safe.height / scale);
            GUI.matrix = previousMatrix;
        }

        private void DrawHud(float width, float height)
        {
            GUI.Box(new Rect(8, 6, width - 16, 84), "FOOD TOWER DEFENSE");
            var statusStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(8, 34, width - 16, 22),
                $"Coins {currency}     Base {baseHealth}     Wave {waves.Wave}/{waves.TotalWaves}", statusStyle);
            GUI.Label(new Rect(8, 59, width - 16, 22), message, statusStyle);

            float footerY = height - 118;
            GUI.Box(new Rect(8, footerY, width - 16, 112), GUIContent.none);
            float buttonWidth = (width - 40) / towerPrefabs.Length;
            GUI.enabled = !Lost && !Won;
            for (int i = 0; i < towerPrefabs.Length; i++)
            {
                TowerStats stats = towerPrefabs[i].Stats;
                Color previousColor = GUI.backgroundColor;
                if (selection == i)
                    GUI.backgroundColor = new Color(1f, 0.85f, 0.5f);
                if (GUI.Button(new Rect(14 + i * (buttonWidth + 6), footerY + 9, buttonWidth, 44),
                    $"{stats.DisplayName}\n{stats.Cost} coins"))
                {
                    selection = i;
                    message = $"Tap a green tile to build {stats.DisplayName}.";
                }
                GUI.backgroundColor = previousColor;
            }

            GUI.enabled = true;
            var waveButton = new Rect(14, footerY + 60, width - 28, 42);
            if (Lost || Won)
            {
                if (GUI.Button(waveButton, Lost ? "Base lost  |  Play again" : "Five waves cleared  |  Play again"))
                    SceneManager.LoadScene(gameObject.scene.buildIndex);
            }
            else
            {
                GUI.enabled = !waves.InProgress;
                if (GUI.Button(waveButton, waves.InProgress ? "Wave in progress" : $"Start wave {waves.Wave + 1}"))
                    waves.BeginNextWave(ResolveEnemy);
                GUI.enabled = true;
            }
        }
    }
}
