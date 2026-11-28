using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FoodTowerDefense
{
    public sealed class WaveDirector : MonoBehaviour
    {
        private static readonly int[] EnemyCounts = { 6, 9, 12, 15, 18 };
        private static readonly float[] SpawnIntervals = { 1.25f, 1.05f, 0.9f, 0.75f, 0.65f };

        [SerializeField] private Enemy enemyPrefab;

        private readonly List<Enemy> active = new List<Enemy>();
        private Action<Enemy, bool> enemyResolved;
        private bool spawning;

        public int Wave { get; private set; }
        public int TotalWaves => EnemyCounts.Length;
        public bool InProgress => spawning || active.Count > 0;
        public IReadOnlyList<Enemy> ActiveEnemies => active;

        public void BeginNextWave(Action<Enemy, bool> onResolved)
        {
            if (InProgress || Wave >= TotalWaves)
                return;

            enemyResolved = onResolved;
            Wave++;
            StartCoroutine(SpawnWave(Wave - 1));
        }

        public void StopBattle()
        {
            StopAllCoroutines();
            spawning = false;

            foreach (Enemy enemy in active)
            {
                enemy.gameObject.SetActive(false);
                Destroy(enemy.gameObject);
            }

            active.Clear();
        }

        private IEnumerator SpawnWave(int index)
        {
            spawning = true;
            var delay = new WaitForSeconds(SpawnIntervals[index]);
            for (int i = 0; i < EnemyCounts[index]; i++)
            {
                int row = Board.LaneRow((index + i) % Board.LaneCount);
                Vector2 start = Board.Center(new Vector2Int(-1, row));
                Vector2 end = Board.Center(new Vector2Int(Board.Columns, row));
                Enemy enemy = Instantiate(enemyPrefab, start, Quaternion.identity, transform);
                active.Add(enemy);
                enemy.Spawn(end, Resolve);

                if (i + 1 < EnemyCounts[index])
                    yield return delay;
            }

            spawning = false;
        }

        private void Resolve(Enemy enemy, bool defeated)
        {
            active.Remove(enemy);
            enemyResolved(enemy, defeated);
        }
    }
}
