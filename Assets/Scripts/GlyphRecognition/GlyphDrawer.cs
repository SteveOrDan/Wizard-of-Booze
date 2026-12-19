using System;
using System.Collections;
using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GlyphRecognition
{
    public class GlyphDrawer : MaskableGraphic, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private DrunkCursor cursor;
        private bool _drawing;
        
        [SerializeField] private float thickness = 6f;
        [SerializeField] private float minPointDistance = 2f;
    
        [SerializeField] private AnimationCurve taperCurve;
        [SerializeField] private float taperLength = 30f;

        [SerializeField] private OneEuroFilter smoothing = new ();

        private readonly List<List<Vector2>> _strokes = new ();
    
        // How far a corner may stick out, in half-thicknesses. Sharper turns get a slightly thinner corner instead of a long spike
        private const float MITER_LIMIT = 2f;

        private readonly List<Vector2> _points = new ();
        private readonly List<float> _distances = new ();

        /// The next press wipes the current drawing first, so a finished glyph stays visible until you start a new one
        public bool ClearOnNextStroke { get; set; }

        public int StrokesCount => _strokes.Count;

        [Tooltip("When on strokes do not time out. Used for saving glyphs templates.")]
        [SerializeField] private bool glyphCreationMode;
        [SerializeField] private float timeToConsiderStrokesComplete;
        private float _pointerUpTimer;
        
        private bool _isPointerUp;
        
        public event Action<Vector2[][]> GlyphFinished;

        private void Update()
        {
            if (_drawing)
            {
                Draw();
            }

            if (glyphCreationMode)
                return;

            if (_isPointerUp)
            {
                _pointerUpTimer += Time.unscaledDeltaTime;

                if (_pointerUpTimer >= timeToConsiderStrokesComplete)
                {
                    var strokes = GetStrokes();
                    _isPointerUp = false;
                    Clear();
                    GlyphFinished?.Invoke(strokes);
                }
            }
        }

        public Vector2[][] GetStrokes()
        {
            var strokes = new Vector2[_strokes.Count][];
            for (int i = 0; i < _strokes.Count; i++)
                strokes[i] = _strokes[i].ToArray();
            return strokes;
        }

        public void Clear()
        {
            _strokes.Clear();
            ClearOnNextStroke = false;
            SetVerticesDirty();
        }

        public void Show(Vector2[][] strokes)
        {
            _strokes.Clear();
            foreach (var s in strokes)
                _strokes.Add(new List<Vector2>(s));
            SetVerticesDirty();
        }
        
        public void Flash(Vector2[][] strokes, Color tint, float seconds)
        {
            StopAllCoroutines();
            color = tint;
            Show(strokes);
            StartCoroutine(ClearAfter(seconds));
        }

        private IEnumerator ClearAfter(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            Clear();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) 
                return;

            _drawing = true;
            _isPointerUp = false;
            _pointerUpTimer = 0f;
        
            if (ClearOnNextStroke)
            {
                _strokes.Clear();
                ClearOnNextStroke = false;
            }
        
            Vector2 p = ToLocal();
            smoothing.Reset();
            smoothing.Filter(p, Time.unscaledTime);
        
            _strokes.Add(new List<Vector2> { p, p });
            SetVerticesDirty();
        }
        
        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) 
                return;

            Draw();

            _drawing = false;
            _isPointerUp = true;
        }

        private void Draw()
        {
            if (_strokes.Count == 0) 
                return;
        
            Vector2 raw = ToLocal();
            Vector2 smoothed = smoothing.Filter(raw, Time.unscaledTime);
            var stroke = _strokes[^1];
        
            stroke.RemoveAt(stroke.Count - 1); // old tip
            if ((smoothed - stroke[^1]).sqrMagnitude >= minPointDistance * minPointDistance)
                stroke.Add(smoothed);
            stroke.Add(raw);
            SetVerticesDirty();
        }
    
        private Vector2 ToLocal()
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform, cursor.ScreenPosition, null, out Vector2 p);
            return p;
        }
    
        // Miter joins: two vertices per point
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            float half = thickness * 0.5f;
        
            foreach (var stroke in _strokes)
            {
                // Repeated points have no direction (resampled templates end with copies of the last point)
                _points.Clear();
                foreach (var p in stroke)
                {
                    if (_points.Count == 0 || (p - _points[^1]).sqrMagnitude > 1e-6f)
                        _points.Add(p);
                }
                if (_points.Count < 2) continue;
            
                _distances.Clear();
                _distances.Add(0f);
                for (int i = 1; i < _points.Count; i++)
                    _distances.Add(_distances[^1] + Vector2.Distance(_points[i - 1], _points[i]));
                float strokeLength = _distances[^1];
            
                int start = vh.currentVertCount;
                for (int i = 0; i < _points.Count; i++)
                {
                    // The ends have only one segment, so it's used as both incoming and outgoing direction
                    Vector2 dirIn = (_points[i > 0 ? i : 1] - _points[i > 0 ? i - 1 : 0]).normalized;
                    Vector2 dirOut = i < _points.Count - 1 ? (_points[i + 1] - _points[i]).normalized : dirIn;
                    Vector2 normalIn = new Vector2(-dirIn.y, dirIn.x);
                    Vector2 normalOut = new Vector2(-dirOut.y, dirOut.x);
                
                    Vector2 miter = normalIn + normalOut;
                    miter = miter.sqrMagnitude > 1e-6f ? miter.normalized : normalIn; // exact U-turn: no bisector
                
                    // Keeps the edges at half thickness from both segments; the cos shrinks as the turn gets sharper
                    float length = half / Mathf.Max(Vector2.Dot(miter, normalIn), 1f / MITER_LIMIT);
                    // Taper: both ends are pointy. A stroke shorter than two taper lengths never reaches full width.
                    float fromEnd = Mathf.Min(_distances[i], strokeLength - _distances[i]);
                    if (taperLength > 0f)
                        length *= taperCurve.Evaluate(Mathf.Clamp01(fromEnd / taperLength));
                
                    Vector2 offset = miter * length;
                
                    vh.AddVert(_points[i] - offset, color, Vector4.zero);
                    vh.AddVert(_points[i] + offset, color, Vector4.zero);
                
                    if (i == 0) continue;
                    int v = start + 2 * i;
                    vh.AddTriangle(v - 2, v - 1, v + 1);
                    vh.AddTriangle(v + 1, v, v - 2);
                }
            }
        }
    }
}
