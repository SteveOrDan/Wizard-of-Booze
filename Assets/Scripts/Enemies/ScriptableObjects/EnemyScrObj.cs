using UnityEngine;

namespace Enemies.ScriptableObjects
{
    [CreateAssetMenu(fileName = "Enemy", menuName = "Enemy")]
    public class EnemyScrObj : ScriptableObject
    {
        public string enemyName;
        public Enemy prefab;
        
        public float attack;
        public float maxHealth;
        public float speed;
        public float attackSpeed;
    }
}