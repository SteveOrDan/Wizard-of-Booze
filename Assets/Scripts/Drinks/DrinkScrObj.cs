using Player;
using UnityEngine;

namespace Drinks
{
    [CreateAssetMenu(fileName = "DrinkScrObj", menuName = "Drink")]
    public class DrinkScrObj : ScriptableObject
    {
        public string drinkName;
        public Sprite drinkSprite;
        [Range(0f, 1f)] public float drunkness;
        public StatsBuff buff;
        [Tooltip("If duration <= 0, the buff is considered permanent")]
        public float duration;
    }
}