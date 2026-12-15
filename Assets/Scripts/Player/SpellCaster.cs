using System.Collections.Generic;
using GlyphRecognition;
using Spells;
using Spells.ScriptableObjects;
using UnityEngine;

namespace Player
{
    public class SpellCaster : MonoBehaviour
    {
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
            
            foreach (var spell in spellsDatabase.allSpells)
            {
                _loadout.Add(GestureXML.ReadGestureFromXML(spell.glyphXML.text), spell);
            }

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
                    GlyphDirection(result),
                    Accuracy(result.Distance),
                    result.Intent);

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
            var ground = new Plane(Vector3.up, transform.position);
            
            return ground.Raycast(ray, out float t) ? ray.GetPoint(t) : transform.position;
        }

        // Direction of the cast based on the angle
        private Vector3 GlyphDirection(in RecognitionResult result)
        {
            Vector2 forward = new(Mathf.Sin(result.Angle), Mathf.Cos(result.Angle));
            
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