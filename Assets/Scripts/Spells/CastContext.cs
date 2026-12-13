using UnityEngine;

namespace Spells
{
    public readonly struct CastContext
    {
        public readonly Transform Caster;
        public readonly Vector3 AimPoint;
        public readonly float Dimension;
        public readonly float GlyphAngle;
        public readonly float Accuracy;
        public readonly float Intent;

        public CastContext(Transform caster, Vector3 aimPoint, float dimension, float glyphAngle, float accuracy, float intent)
        {
            Caster = caster;
            AimPoint = aimPoint;
            Dimension = dimension;
            GlyphAngle = glyphAngle;
            Accuracy = accuracy;
            Intent = intent;
        }
    }
}