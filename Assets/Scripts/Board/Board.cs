using UnityEngine;

namespace FoodTowerDefense
{
    internal sealed class Board
    {
        public const int Columns = 10;
        public const int Rows = 8;
        public const int LaneCount = 2;

        private readonly bool[,] occupied = new bool[Columns, Rows];

        public Board(Transform parent)
        {
            for (int row = 0; row < Rows; row++)
            {
                for (int column = 0; column < Columns; column++)
                {
                    bool path = IsPath(row);
                    Color color = path
                        ? new Color32(205, 161, 101, 255)
                        : (row + column) % 2 == 0
                            ? new Color32(70, 119, 100, 255)
                            : new Color32(62, 107, 91, 255);
                    var tile = new GameObject(path ? "Path tile" : "Build tile");
                    tile.transform.SetParent(parent, false);
                    tile.transform.position = Center(new Vector2Int(column, row));
                    tile.transform.localScale = Vector3.one * 0.94f;
                    BoardArt.Draw(tile, BoardArt.Square, color, 0);
                }
            }
        }

        public static int LaneRow(int lane) => lane == 0 ? 2 : 5;

        private static bool IsPath(int row) => row == LaneRow(0) || row == LaneRow(1);

        // Row zero is at the top. World coordinates are centered on the board.
        public static Vector2 Center(Vector2Int cell) =>
            new Vector2(cell.x + 0.5f - Columns / 2f, Rows / 2f - cell.y - 0.5f);

        public static Vector2Int CellAt(Vector2 world) =>
            new Vector2Int(Mathf.FloorToInt(world.x + Columns / 2f),
                Mathf.FloorToInt(Rows / 2f - world.y));

        public bool CanBuild(Vector2Int cell) =>
            cell.x >= 0 && cell.x < Columns && cell.y >= 0 && cell.y < Rows &&
            !IsPath(cell.y) && !occupied[cell.x, cell.y];

        public void Occupy(Vector2Int cell) => occupied[cell.x, cell.y] = true;
    }
}
