using UnityEngine;

namespace FoodTowerDefense
{
    [CreateAssetMenu(menuName = "Food Tower Defense/Tower Stats")]
    public sealed class TowerStats : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField, Min(1)] private int cost = 40;
        [SerializeField, Min(1)] private int damage = 10;
        [SerializeField, Min(0.1f)] private float range = 2f;
        [SerializeField, Min(0.05f)] private float shotInterval = 0.65f;
        [SerializeField] private Color color = Color.white;

        public string DisplayName => displayName;
        public int Cost => cost;
        public int Damage => damage;
        public float Range => range;
        public float ShotInterval => shotInterval;
        public Color Color => color;
    }
}
