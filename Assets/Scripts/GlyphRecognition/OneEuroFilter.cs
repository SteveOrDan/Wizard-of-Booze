using System;
using UnityEngine;

namespace GlyphRecognition
{
    /// One Euro filter (Casiez et al. 2012): a low-pass filter whose cutoff rises with speed.
    /// Slow movement is smoothed a lot (removes jitter), fast movement barely at all (no lag, corners stay sharp).
    [Serializable]
    public class OneEuroFilter
    {
        [Tooltip("Smoothing when moving slowly, in Hz. Lower = less jitter, more lag at low speed.")]
        [SerializeField] private float minCutoff = 1f;
        [Tooltip("How fast the cutoff rises with speed (per unit of distance). Higher = less lag when moving fast.")]
        [SerializeField] private float beta = 0.05f;
        [Tooltip("Smoothing of the speed estimate itself, in Hz.")]
        [SerializeField] private float derivativeCutoff = 1f;

        private Vector2 _value, _speed;
        private float _lastTime;
        private bool _started;

        public OneEuroFilter() { }

        public OneEuroFilter(float minCutoff, float beta, float derivativeCutoff = 1f)
        {
            this.minCutoff = minCutoff;
            this.beta = beta;
            this.derivativeCutoff = derivativeCutoff;
        }

        public void Reset() => _started = false;

        public Vector2 Filter(Vector2 raw, float time)
        {
            if (!_started)
            {
                _started = true;
                _value = raw;
                _speed = Vector2.zero;
                _lastTime = time;
                return raw;
            }

            float dt = Mathf.Max(time - _lastTime, 1e-4f);
            _lastTime = time;

            _speed = Vector2.Lerp(_speed, (raw - _value) / dt, Alpha(derivativeCutoff, dt));
            float cutoff = minCutoff + beta * _speed.magnitude;
            _value = Vector2.Lerp(_value, raw, Alpha(cutoff, dt));
            return _value;
        }

        private static float Alpha(float cutoff, float dt)
        {
            float tau = 1f / (2f * Mathf.PI * cutoff);
            return dt / (dt + tau);
        }
    }
}
