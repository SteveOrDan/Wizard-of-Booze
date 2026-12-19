using System.Collections.Generic;
using GlyphRecognition;
using Spells;
using Spells.ScriptableObjects;
using UI;
using UnityEngine;

namespace Player
{
    public class SpellCaster : MonoBehaviour
    {
        public const int MAX_SPELL_SLOTS = 4;
        [SerializeField] private SpellScrObj[] initialLoadout = new SpellScrObj[MAX_SPELL_SLOTS];
        [SerializeField] private LoadoutUI loadoutUI;
        
        private Dictionary<GlyphGesture, SpellScrObj> _loadout;
        private GlyphRecognizer _recognizer;
        [SerializeField] private PlayerStats playerStats;
        
        [SerializeField] private SpellsDatabaseScrObj spellsDatabase;
        
        [SerializeField] private Camera mainCamera;
        [SerializeField] private Transform casterTransform;
        [SerializeField] private GlyphDrawer glyphDrawer;
        
        // These 2 values are still distances (More power when distance is closer to 0)
        [SerializeField] private float misfireThreshold; // Distance after which the spell misfires
        [SerializeField] private float fullPowerThreshold; // At what distance the spell keeps full power
        
        [SerializeField] private float intentThreshold;

        [SerializeField] private GlyphDrawer flashDrawer;
        
        [SerializeField] private Color weakInk;
        [SerializeField] private Color strongInk;
        [SerializeField] private Color ashInk;
        
        private void OnEnable()
        {
            glyphDrawer.GlyphFinished += OnGlyphFinished;
        }

        private void OnDisable()
        {
            glyphDrawer.GlyphFinished -= OnGlyphFinished;
        }
        
        private void Awake()
        {
            _loadout = new Dictionary<GlyphGesture, SpellScrObj>();
            
            Sprite[] loadoutSprites = new Sprite[MAX_SPELL_SLOTS];

            for (int i = 0; i < MAX_SPELL_SLOTS; i++)
            {
                if (initialLoadout[i] == null)
                    continue;
                
                _loadout.Add(GestureXML.ReadGestureFromXML(initialLoadout[i].glyphXML.text), initialLoadout[i]);
                loadoutSprites[i] = initialLoadout[i].icon;
            }
            
            loadoutUI.SetLoadout(loadoutSprites);

            _recognizer = new GlyphRecognizer(_loadout.Keys);
        }

        private void OnGlyphFinished(Vector2[][] strokes)
        {
            RecognitionResult result = _recognizer.Recognize(strokes);

            GlyphGesture recognizedGesture = result.RecognizedGesture;

            if (recognizedGesture == null || 
                result.Distance > misfireThreshold || 
                result.Intent < intentThreshold)
            {
                // TODO: Misfire
                flashDrawer.Flash(strokes, ashInk, 0.4f);
                
                // Distance and intent misfire could be implemented as a specific method in each spell,
                // so each spell has an interesting misfire
            }
            else if (_loadout.TryGetValue(recognizedGesture, out SpellScrObj spell))
            {
                CastContext ctx = new(
                    casterTransform,
                    playerStats,
                    strokes,
                    AimPoint(result.Centroid),
                    result.Scale,
                    result.Angle,
                    GlyphDirection(result, spell.templateForward),
                    Accuracy(result.Distance),
                    result.Intent);
                
                flashDrawer.Flash(strokes, Color.Lerp(weakInk, strongInk, ctx.Accuracy), 0.25f);

                spell.Cast(ctx);
            }
            else
            {
                Debug.LogWarning("Couldn't recognize gesture: " + recognizedGesture.Name);
            }
        }

        // World position of the centroid
        private Vector3 AimPoint(Vector2 centroid)
        {
            Vector2 screen = RectTransformUtility.WorldToScreenPoint(null, glyphDrawer.rectTransform.TransformPoint(centroid));
            Ray ray = mainCamera.ScreenPointToRay(screen);
            var ground = new Plane(Vector3.up, casterTransform.position);
            
            return ground.Raycast(ray, out float t) ? ray.GetPoint(t) : casterTransform.position;
        }

        // Direction of the cast based on the angle
        private Vector3 GlyphDirection(in RecognitionResult result, float templateForward)
        {
            float angle = result.Angle + templateForward * Mathf.Deg2Rad;
            Vector2 forward = new(Mathf.Sin(angle), Mathf.Cos(angle));
            
            // * 100f helps with float approximation error
            return (AimPoint(result.Centroid + forward * 100f) - AimPoint(result.Centroid)).normalized;
        }

        // Calculate spell accuracy based on distance
        private float Accuracy(float distance)
        {
            return Mathf.InverseLerp(misfireThreshold, fullPowerThreshold, distance);
        }
    }
}