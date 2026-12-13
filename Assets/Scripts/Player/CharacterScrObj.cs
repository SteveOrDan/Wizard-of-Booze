using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Player
{
    [System.Serializable]
    public struct StatEntry
    {
        public StatType statType;
        public float value;
    }
    
    [CreateAssetMenu(fileName = "CharacterScrObj", menuName = "Character")]
    public class CharacterScrObj : ScriptableObject
    {
        public string CharacterName;
        public Image CharacterIcon;
        public GameObject CharacterPrefab;
        
        public List<StatEntry> Stats;
    }
}