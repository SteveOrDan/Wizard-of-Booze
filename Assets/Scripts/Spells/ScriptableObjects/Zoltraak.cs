namespace Spells.ScriptableObjects
{
    public class Zoltraak : SpellScrObj
    {
        public ZoltraakRay prefab;
        public float damage;
        public float length = 20f;
        public float width = 1f;
        public float duration = 1f;
        
        public override void Cast(in CastContext ctx)
        {
            Instantiate(prefab).Fire(ctx.Caster.position, ctx.GlyphDirection, length, width, duration, CalculateDamage(damage, ctx));
        }
    }
}