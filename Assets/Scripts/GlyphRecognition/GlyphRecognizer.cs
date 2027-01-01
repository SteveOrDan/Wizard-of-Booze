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
                float distance = BestMatch(drawn, template, limit, out float angle);
                ranking.Add(new TemplateMatch(template, distance, angle));
            }

            ranking.Sort((first, second) => first.Distance.CompareTo(second.Distance));
            return new RecognitionResult(ranking, drawn.Centroid, drawn.Scale);
        }
        
        // Every option of a stroke pair is a point (dot, cross), and a combination scores by the sum of its points.
        // The score is convex in that sum, so the best one is a corner of the hull of all sums: the Minkowski sum
        // of each pair's hull. Cost = strokes! * corners
        private float BestMatch(GlyphGesture drawn, GlyphGesture template, float maxRotation, out float bestAngle)
        {
            int count = drawn.StrokesCount;
            
            var hulls = new Vector2[count * count][];
            var norms = new float[count * count];
            for (int drawnIndex = 0; drawnIndex < count; drawnIndex++)
            {
                for (int templateIndex = 0; templateIndex < count; templateIndex++)
                {
                    float weight = 0.5f * (drawn.StrokeWeights[drawnIndex] + template.StrokeWeights[templateIndex]);
                    hulls[drawnIndex * count + templateIndex] = PairHull(
                        drawn.Strokes[drawnIndex], template.Strokes[templateIndex], weight,
                        template.Closed[templateIndex], out norms[drawnIndex * count + templateIndex]);
                }
            }
            
            float cosMax = Mathf.Cos(maxRotation);
            float sinMax = Mathf.Sin(maxRotation);
            float bestSqrDistance = float.MaxValue;
            Vector2 bestSum = Vector2.zero;
            
            // drawnIndex = drawn stroke to pair next, usedMask = template strokes already paired,
            // sums = hull of the (dot, cross) sums so far,
            // normsSum = norms so far (the same for every option of a pair)
            void Search(int drawnIndex, int usedMask, Vector2[] sums, float normsSum)
            {
                if (drawnIndex == count)
                {
                    foreach (Vector2 sum in sums)
                    {
                        // Best rotation in closed form, clamped to the tolerance
                        float magnitude = sum.magnitude;
                        float aligned = sum.x >= magnitude * cosMax ? magnitude : sum.x * cosMax + Mathf.Abs(sum.y) * sinMax;
                        float sqrDistance = normsSum - 2f * aligned;
                        
                        if (sqrDistance < bestSqrDistance)
                        {
                            bestSqrDistance = sqrDistance;
                            bestSum = sum;
                        }
                    }
                    return;
                }
                
                for (int templateIndex = 0; templateIndex < count; templateIndex++)
                {
                    if ((usedMask & (1 << templateIndex)) != 0)
                        continue;
                    
                    Search(drawnIndex + 1, usedMask | (1 << templateIndex),
                        Minkowski(sums, hulls[drawnIndex * count + templateIndex]),
                        normsSum + norms[drawnIndex * count + templateIndex]);
                }
            }
            
            Search(0, 0, new[] { Vector2.zero }, 0f);
            
            bestAngle = Mathf.Clamp(Mathf.Atan2(bestSum.y, bestSum.x), -maxRotation, maxRotation);
            return Mathf.Sqrt(Mathf.Max(bestSqrDistance, 0f));
        }
        
        // Hull of the (dot, cross) of a drawn stroke against a template stroke, in both directions and, for closed
        // template strokes, from every start point. norms is the same for all of them
        private Vector2[] PairHull(Vector2[] drawnStroke, Vector2[] templateStroke, float weight, bool closed, out float norms)
        {
            int pointCount = drawnStroke.Length;
            // A closed stroke's last point repeats its first: use the distinct ones only
            int distinctCount = closed ? pointCount - 1 : pointCount;
            int shifts = closed ? distinctCount : 1;
            weight /= distinctCount;
            
            norms = 0f;
            for (int i = 0; i < distinctCount; i++)
                norms += drawnStroke[i].sqrMagnitude + templateStroke[i].sqrMagnitude;
            norms *= weight;
            
            var options = new List<Vector2>(2 * shifts);
            for (int shift = 0; shift < shifts; shift++)
            {
                for (int reversed = 0; reversed < 2; reversed++)
                {
                    float dot = 0f, cross = 0f;
                    
                    for (int i = 0; i < distinctCount; i++)
                    {
                        int drawnPointIndex = closed
                            ? (reversed == 1 ? shift - i + distinctCount : shift + i) % distinctCount
                            : (reversed == 1 ? pointCount - 1 - i : i);
                        Vector2 drawnPoint = drawnStroke[drawnPointIndex];
                        Vector2 templatePoint = templateStroke[i];
                        
                        dot += drawnPoint.x * templatePoint.x + drawnPoint.y * templatePoint.y;
                        cross += drawnPoint.x * templatePoint.y - drawnPoint.y * templatePoint.x;
                    }
                    
                    options.Add(new Vector2(weight * dot, weight * cross));
                }
            }
            
            return Hull(options);
        }
        
        // Convex hull (Andrew's monotone chain), counterclockwise from the lowest-left point
        private Vector2[] Hull(List<Vector2> points)
        {
            points.Sort((first, second) => first.x != second.x ? first.x.CompareTo(second.x) : first.y.CompareTo(second.y));
            if (points.Count < 3)
                return points.ToArray();
            
            var hull = new Vector2[2 * points.Count];
            int hullCount = 0;
            for (int i = 0; i < points.Count; i++)
            {
                while (hullCount >= 2 && Cross(hull[hullCount - 2], hull[hullCount - 1], points[i]) <= 0f) hullCount--;
                hull[hullCount++] = points[i];
            }
            for (int i = points.Count - 2, lower = hullCount + 1; i >= 0; i--)
            {
                while (hullCount >= lower && Cross(hull[hullCount - 2], hull[hullCount - 1], points[i]) <= 0f) hullCount--;
                hull[hullCount++] = points[i];
            }
            
            System.Array.Resize(ref hull, hullCount - 1); // The last point repeats the first
            return hull;
        }
        
        // Minkowski sum of two convex polygons: hull of every pairwise vertex sum. Slower than merging the edges by
        // angle, but that merge breaks on near-vertical edges, where rounding can flip an edge's direction
        private Vector2[] Minkowski(Vector2[] polygonA, Vector2[] polygonB)
        {
            var sums = new List<Vector2>(polygonA.Length * polygonB.Length);
            foreach (Vector2 pointA in polygonA)
                foreach (Vector2 pointB in polygonB)
                    sums.Add(pointA + pointB);
            
            return Hull(sums);
        }
        
        private static float Cross(Vector2 origin, Vector2 pointA, Vector2 pointB) =>
            (pointA.x - origin.x) * (pointB.y - origin.y) - (pointA.y - origin.y) * (pointB.x - origin.x);
    }
}