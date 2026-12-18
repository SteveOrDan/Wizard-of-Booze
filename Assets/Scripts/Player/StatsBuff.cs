using UnityEngine;

namespace Player
{
    [System.Serializable]
    public struct StatsBuff
    {
        public BuffValues[] statBuffValues;
        public Sprite icon;
        public bool isStackable;
        [Min(0)] public int maxStacks;
    }
    
    [System.Serializable]
    public struct BuffValues
    {
        public StatType statType;
        public float flat;
        public float percent;
    }
}