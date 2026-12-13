using UnityEngine;

namespace Spells
{
    public abstract class SpellScrObj : ScriptableObject
    {
        public string displayName;
        public TextAsset glyphXML;
        public float fullAccuracyDistance = 0.15f;
        public float misfireDistance = 0.5f;
        public float cooldown;

        public abstract void Cast(in CastContext ctx);
    }

    [CreateAssetMenu(fileName = "SpellScrObj", menuName = "Spells/Projectile spell")]
    public class ProjectileSpellScrObj : SpellScrObj
    {
        public Projectile prefab;
        public float speed;
        public float damage;
        
        public override void Cast(in CastContext ctx)
        {
            Vector3 dir = ctx.AimPoint - ctx.Caster.position; dir.y = 0f;
            // Instantiate(prefab, ctx.Caster.position, Quaternion.LookRotation(dir))
            //     .Launch(speed, damage * Mathf.Lerp(0.5f, 1f, ctx.Accuracy));
        }
    }
}