using UnityEngine;

namespace FoodTowerDefense
{
    [CreateAssetMenu(menuName = "Food Tower Defense/Enemy Stats")]
    public sealed class EnemyStats : ScriptableObject
    {
        [SerializeField, Min(1)] private int health = 36;
        [SerializeField, Min(0.1f)] private float speed = 1.4f;
        [SerializeField, Min(0)] private int reward = 9;
        [SerializeField, Min(1)] private int baseDamage = 1;
        [SerializeField] private Color color = Color.white;

        public int Health => health;
        public float Speed => speed;
        public int Reward => reward;
        public int BaseDamage => baseDamage;
        public Color Color => color;
    }
}
