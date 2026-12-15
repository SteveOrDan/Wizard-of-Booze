using UnityEngine;

namespace Spells.ScriptableObjects
{
    public class Void : SpellScrObj
    {
        public VoidZone prefab;
        public float damagePerSecond;
        public float radius = 4f;
        public float duration = 3f;
        public float pullSpeed = 6f; // Must be greater than enemies speed to actually pull them in
        
        public override void Cast(in CastContext ctx)
        {
            Vector3 spawnPoint = ctx.AimPoint;
            spawnPoint.y = 0;
            
            Instantiate(prefab, spawnPoint, Quaternion.identity).Open(radius, duration, pullSpeed, CalculateDamage(damagePerSecond, ctx));
        }
    }
}