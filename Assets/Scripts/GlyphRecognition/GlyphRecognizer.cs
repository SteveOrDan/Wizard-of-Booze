using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GlyphRecognition
{
    public readonly struct TemplateMatch
    {
        public readonly GlyphGesture Template;
        // Weighted RMS distance
        public readonly float Distance;
        // Rotation (radians) that aligned the drawing to the template
        public readonly float Angle;

        public TemplateMatch(GlyphGesture template, float distance, float angle)
        {
            Template = template;
            Distance = distance;
            Angle = angle;
        }

        public override string ToString() => $"{Template.Name}: {Distance:F3} ({Angle * Mathf.Rad2Deg:F0}°)";
    }

    public readonly struct RecognitionResult
    {
        public readonly IReadOnlyList<TemplateMatch> Ranking;

        public readonly Vector2 Centroid;
        public readonly float Scale;

        /// Best matching template, or null if no template has this many strokes
        public GlyphGesture RecognizedGesture => Ranking.Count > 0 ? Ranking[0].Template : null;
    
        /// Distance of the best match
        public float Distance => Ranking.Count > 0 ? Ranking[0].Distance : float.MaxValue;
    
        /// Rotation of the best match
        public float Angle => Ranking.Count > 0 ? Ranking[0].Angle : 0f;
    
        /// Distance from second-best template
        public float Intent => Ranking.Count > 1 ? Ranking[1].Distance - Ranking[0].Distance : float.PositiveInfinity;

        public RecognitionResult(IReadOnlyList<TemplateMatch> ranking, Vector2 centroid, float scale)
        {
            Ranking = ranking;
            Centroid = centroid;
            Scale = scale;
        }
    }

    public class GlyphRecognizer
    {
        // Wobble tolerance for spells that aren't oriented. Oriented spells accept any angle.
        private const float MAX_ROTATION_DEGREES = 20f;

        private readonly List<GlyphGesture> _templates;

        public GlyphRecognizer(IEnumerable<GlyphGesture> gestures)
        {
            _templates = gestures.ToList();
        }
    
        public RecognitionResult Recognize(Vector2[][] drawnRawStrokes)
        {
            var drawn = new GlyphGesture("", drawnRawStrokes);
            var ranking = new List<TemplateMatch>();

            foreach (var template in _templates)
            {
                // Only check spells with same strokes count
                if (template.StrokesCount != drawn.StrokesCount) continue;

                float limit = template.Oriented ? Mathf.PI : MAX_ROTATION_DEGREES * Mathf.Deg2Rad;
                float d = BestMatch(drawn, template, limit, out float angle);
                ranking.Add(new TemplateMatch(template, d, angle));
            }

            ranking.Sort((x, y) => x.Distance.CompareTo(y.Distance));
            return new RecognitionResult(ranking, drawn.Centroid, drawn.Scale);
        }

        private float BestMatch(GlyphGesture drawn, GlyphGesture template, float maxRotation, out float bestAngle)
        {
            float best = float.MaxValue;
            bestAngle = 0f;
            int strokesCount = drawn.StrokesCount;

            // Mask is based on the combinations of all strokes directions
            // If a bit is 1, that stroke was matched in reversed direction
            for (int mask = 0; mask < (1 << strokesCount); mask++)
            {
                float dot = 0f;
                float cross = 0f;
                float norms = 0f;

                for (int j = 0; j < strokesCount; j++)
                {
                    Vector2[] sDrawn = drawn.Strokes[j];
                    Vector2[] sTemplate = template.Strokes[j];
                    bool reversed = (mask & (1 << j)) != 0;
                
                    float w = 0.5f * (drawn.StrokeWeights[j] + template.StrokeWeights[j]) / sDrawn.Length;
                    float sDot = 0f, sCross = 0f, sNorms = 0f;

                    for (int i = 0; i < sDrawn.Length; i++)
                    {
                        Vector2 p = sDrawn[reversed ? sDrawn.Length - 1 - i : i];
                        Vector2 q = sTemplate[i];

                        sDot += p.x * q.x + p.y * q.y;
                        sCross += p.x * q.y - p.y * q.x;
                        sNorms += p.sqrMagnitude + q.sqrMagnitude;
                    }

                    dot += w * sDot;
                    cross += w * sCross;
                    norms += w * sNorms;
                }

                // Best rotation in closed form (2D Procrustes), clamped to the tolerance.
                // Distance is a cosine around the optimum, so the clamped angle is the best one allowed.
                float angle = Mathf.Clamp(Mathf.Atan2(cross, dot), -maxRotation, maxRotation);
                float d2 = norms - 2f * (dot * Mathf.Cos(angle) + cross * Mathf.Sin(angle));
                float d = Mathf.Sqrt(Mathf.Max(d2, 0f)); // weights sum to 1, so this is already the weighted RMS

                if (d < best)
                {
                    best = d;
                    bestAngle = angle;
                }
            }
            return best;
        }
    }
}