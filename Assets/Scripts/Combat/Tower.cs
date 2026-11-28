using System.Collections.Generic;
using UnityEngine;

namespace FoodTowerDefense
{
    public sealed class Tower : MonoBehaviour
    {
        [SerializeField] private TowerStats stats;

        private IReadOnlyList<Enemy> enemies;
        private SpriteRenderer glyph;
        private float nextShot;
        private float flashUntil;

        public TowerStats Stats => stats;

        public void Arm(IReadOnlyList<Enemy> activeEnemies, Sprite sprite)
        {
            enemies = activeEnemies;
            transform.localScale = Vector3.one * 0.78f;
            BoardArt.Draw(gameObject, BoardArt.Square, new Color32(31, 40, 49, 255), 1);
            var icon = new GameObject("Food");
            icon.transform.SetParent(transform, false);
            glyph = BoardArt.Draw(icon, sprite, stats.Color, 2);
        }

        private void Update()
        {
            if (enemies == null)
                return;

            glyph.color = Time.time < flashUntil ? Color.white : stats.Color;
            if (Time.time < nextShot)
                return;

            Enemy target = null;
            float bestDistance = stats.Range * stats.Range;
            foreach (Enemy enemy in enemies)
            {
                float distance = (enemy.transform.position - transform.position).sqrMagnitude;
                if (enemy.IsAlive && distance <= bestDistance)
                {
                    target = enemy;
                    bestDistance = distance;
                }
            }

            if (target == null)
                return;

            nextShot = Time.time + stats.ShotInterval;
            flashUntil = Time.time + 0.12f;
            target.TakeDamage(stats.Damage);
        }
    }
}
