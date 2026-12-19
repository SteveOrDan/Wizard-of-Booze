using UnityEngine;

namespace GlyphRecognition
{
    public class GlyphGesture
    {
        private const int SAMPLING_RESOLUTION = 32;
        
        public readonly string Name;
        public readonly Vector2[][] Strokes;
        
        public readonly bool Oriented;
        
        public readonly float[] StrokeWeights;
        
        public readonly Vector2 Centroid;
        public readonly float Scale;
        public readonly bool[] Closed;

        public int StrokesCount => Strokes.Length;

        public GlyphGesture(string name, Vector2[][] rawStrokes, bool oriented = false)
        {
            Name = name;
            Oriented = oriented;
            Strokes = new Vector2[rawStrokes.Length][];
            StrokeWeights = new float[rawStrokes.Length];
            Closed = new bool[rawStrokes.Length];

            float totalLength = 0f;
            for (int i = 0; i < rawStrokes.Length; i++)
            {
                Strokes[i] = Resample(rawStrokes[i]);
                StrokeWeights[i] = StrokeLength(rawStrokes[i]);
                Closed[i] = Vector2.Distance(rawStrokes[i][0], rawStrokes[i][^1]) < 0.2f * StrokeWeights[i];
                totalLength += StrokeWeights[i];
            }

            for (int i = 0; i < StrokeWeights.Length; i++)
            {
                StrokeWeights[i] = totalLength > 1e-5f ? StrokeWeights[i] / totalLength : 1f / StrokeWeights.Length;
            }

            Centroid = ComputeCentroid(Strokes, StrokeWeights);
            Scale = ComputeRmsRadius(Strokes, StrokeWeights, Centroid);

            foreach (var s in Strokes)
            {
                for (int i = 0; i < s.Length; i++)
                {
                    s[i] = (s[i] - Centroid) / Scale;
                }
            }
        }

        // Weighted the same way as the distance in SpellRecognizer, so centering stays the best translation
        private static Vector2 ComputeCentroid(Vector2[][] strokes, float[] weights)
        {
            Vector2 sum = Vector2.zero;

            for (int j = 0; j < strokes.Length; j++)
            {
                float w = weights[j] / strokes[j].Length;
                foreach (var p in strokes[j])
                {
                    sum += w * p;
                }
            }

            return sum;
        }

        // Weighted root-mean-square radius
        private static float ComputeRmsRadius(Vector2[][] strokes, float[] weights, Vector2 centroid)
        {
            float sumSq = 0f;

            for (int j = 0; j < strokes.Length; j++)
            {
                float w = weights[j] / strokes[j].Length;
                foreach (var p in strokes[j])
                {
                    sumSq += w * (p - centroid).sqrMagnitude;
                }
            }

            float rms = Mathf.Sqrt(sumSq);
        
            return rms < 1e-5f ? 1f : rms;
        }
    
        private static Vector2[] Resample(Vector2[] points)
        {
            Vector2[] resampledPoints = new Vector2[SAMPLING_RESOLUTION];
            resampledPoints[0] = points[0];
            int count = 1;

            float resampleStep = StrokeLength(points) / (SAMPLING_RESOLUTION - 1);
            if (resampleStep > 0f)
            {
                float pathDistance = 0f;
            
                for (int i = 1; i < points.Length && count < SAMPLING_RESOLUTION; i++)
                {
                    float pointsDistance = Vector2.Distance(points[i - 1], points[i]);
                
                    if (pathDistance + pointsDistance >= resampleStep)
                    {
                        Vector2 firstPoint = points[i - 1];
                        while (pathDistance + pointsDistance >= resampleStep && count < SAMPLING_RESOLUTION)
                        {
                            float t = pointsDistance > 0f ? Mathf.Clamp01((resampleStep - pathDistance) / pointsDistance) : 0.5f;
                        
                            resampledPoints[count++] = Vector2.Lerp(firstPoint, points[i], t);

                            pointsDistance = pathDistance + pointsDistance - resampleStep;
                            pathDistance = 0f;
                            firstPoint = resampledPoints[count - 1];
                        }
                        pathDistance = pointsDistance;
                    }
                    else
                    {
                        pathDistance += pointsDistance;
                    }
                }
            }

            // pad with the last point if rounding left us short
            while (count < SAMPLING_RESOLUTION)
                resampledPoints[count++] = points[^1];
        
            resampledPoints[^1] = points[^1];
        
            return resampledPoints;
        }
    
        private static float StrokeLength(Vector2[] points)
        {
            float length = 0;
        
            for (int i = 1; i < points.Length; i++)
                length += Vector2.Distance(points[i - 1], points[i]);
        
            return length;
        }
    }
}
