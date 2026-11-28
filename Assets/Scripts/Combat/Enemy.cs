using System;
using UnityEngine;

namespace FoodTowerDefense
{
    public sealed class Enemy : MonoBehaviour
    {
        [SerializeField] private EnemyStats stats;

        private int health;
        private Vector3 destination;
        private Action<Enemy, bool> resolved;

        public bool IsAlive => health > 0;
        public int Reward => stats.Reward;
        public int BaseDamage => stats.BaseDamage;

        public void Spawn(Vector3 end, Action<Enemy, bool> onResolved)
        {
            health = stats.Health;
            destination = end;
            resolved = onResolved;
            transform.localScale = Vector3.one * 0.72f;
            BoardArt.Draw(gameObject, BoardArt.Enemy, stats.Color, 1);
        }

        private void Update()
        {
            if (!IsAlive)
                return;

            transform.position = Vector3.MoveTowards(transform.position, destination, stats.Speed * Time.deltaTime);
            if (transform.position == destination)
                Resolve(false);
        }

        public void TakeDamage(int damage)
        {
            if (!IsAlive)
                return;

            health -= damage;
            if (health <= 0)
                Resolve(true);
        }

        private void Resolve(bool defeated)
        {
            health = 0;
            resolved(this, defeated);
            Destroy(gameObject);
        }
    }
}
