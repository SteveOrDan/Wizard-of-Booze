using UnityEngine;

namespace Spells.ScriptableObjects
{
    public class Fireball : SpellScrObj
    {
        public Projectile prefab;
        public float speed;
        public float damage;
        
        public override void Cast(in CastContext ctx)
        {
            Vector3 origin = ctx.Caster.position;
            Vector3 dir = (ctx.AimPoint - origin).normalized;
            dir.y = 0f;

            Instantiate(prefab, origin, Quaternion.LookRotation(dir)).Launch(dir, speed, CalculateDamage(damage, ctx));
        }
    }
}