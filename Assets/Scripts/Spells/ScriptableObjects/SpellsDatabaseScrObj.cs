using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Spells.ScriptableObjects
{
    [CreateAssetMenu(fileName = "SpellsDB", menuName = "Spells database")]
    public class SpellsDatabaseScrObj : ScriptableObject
    {
        public List<SpellScrObj> allSpells = new ();
        
#if UNITY_EDITOR
        [ContextMenu("Sync spells")]
        private void Sync()
        {
            const string folder = "Assets/ScriptableObjects/Spells";

            // Every spell asset in the project, so existing ones are never recreated
            allSpells = UnityEditor.AssetDatabase.FindAssets("t:SpellScrObj")
                .Select(g => UnityEditor.AssetDatabase.LoadAssetAtPath<SpellScrObj>(UnityEditor.AssetDatabase.GUIDToAssetPath(g)))
                .ToList();

            // One asset for each spell class that has none yet
            foreach (Type type in UnityEditor.TypeCache.GetTypesDerivedFrom<SpellScrObj>())
            {
                if (type.IsAbstract || allSpells.Any(s => s.GetType() == type)) continue;

                var asset = (SpellScrObj)CreateInstance(type);
                UnityEditor.AssetDatabase.CreateAsset(asset, UnityEditor.AssetDatabase.GenerateUniqueAssetPath($"{folder}/{type.Name}.asset"));
                allSpells.Add(asset);
            }

            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.AssetDatabase.SaveAssets();
        }
#endif
    }
}