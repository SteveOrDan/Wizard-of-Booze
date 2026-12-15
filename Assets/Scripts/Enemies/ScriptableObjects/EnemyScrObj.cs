using UnityEngine;

namespace Enemies.ScriptableObjects
{
    public abstract class EnemyScrObj : ScriptableObject
    {
        public string enemyName;
        public Enemy prefab;
        
        public float attack;
        public float maxHealth;
        public float speed;
        public float attackSpeed;
    }
}