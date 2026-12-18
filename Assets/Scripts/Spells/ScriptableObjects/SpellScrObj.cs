using Player;
using UnityEngine;

namespace Spells.ScriptableObjects
{
    public abstract class SpellScrObj : ScriptableObject
    {
        public string displayName;
        public Sprite icon;
        public TextAsset glyphXML;
        [Tooltip("Where the template points, clockwise: 0 = up, 90 = right, 180 = down, -90 = left.\nTo be considered only with rotatable spells.")]
        [Range(-180f, 180f)] public float templateForward;

        public abstract void Cast(in CastContext ctx);
        
        // public abstract void Misfire(in CastContext ctx);

        // Over-crits: when critRate > 100%, one crit is guaranteed and the second is rolled
        // CritDmg > 100% always. No need to do (1 + critDmg)
        // baseDmg * characterMult * lerpSpellAccuracy * (critDmg * numberOfCrits)
        protected float CalculateDamage(float baseDamage, CastContext ctx)
        {
            float critRate = ctx.Stats.Get(StatType.CriticalChance);
            int lastCrit = Random.value < critRate - Mathf.FloorToInt(critRate) ? 1 : 0;

            int crits = Mathf.FloorToInt(critRate) + lastCrit;

            return baseDamage * ctx.Stats.Get(StatType.Attack) * Mathf.Lerp(0.5f, 1f, ctx.Accuracy) *
                   (1f + (ctx.Stats.Get(StatType.CriticalDamage) - 1f) * crits);
        }
    }
}