using Player;
using UnityEngine;

namespace Spells
{
    public readonly struct CastContext
    {
        public readonly Transform Caster; // Where the spell is starting from
        public readonly PlayerStats Stats;
        public readonly Vector2[][] Strokes; // Might need raw strokes to avoid having resampled / resized / moved points
        public readonly Vector3 AimPoint;
        public readonly float Dimension;
        public readonly float GlyphAngle;
        public readonly Vector3 GlyphDirection;
        public readonly float Accuracy;
        public readonly float Intent;

        public CastContext(Transform caster, PlayerStats stats, Vector2[][] strokes, Vector3 aimPoint, float dimension, float glyphAngle, 
            Vector3 glyphDirection, float accuracy, float intent)
        {
            Caster = caster;
            Stats = stats;
            Strokes = strokes;
            AimPoint = aimPoint;
            Dimension = dimension;
            GlyphAngle = glyphAngle;
            GlyphDirection = glyphDirection;
            Accuracy = accuracy;
            Intent = intent;
        }
    }
}