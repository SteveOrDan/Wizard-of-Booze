using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;

namespace GlyphRecognition
{
    /// Test scene glue: hook each button's OnClick to the method with the same name. Results go to the Console.
    public class SpellTestUI : MonoBehaviour
    {
        [SerializeField] private GlyphDrawer drawer;
        [SerializeField] private TMP_InputField spellNameInput;

        // Own list instead of SpellRecognizer's, so Load All can reload after a save
        private readonly List<GlyphGesture> _templates = new ();

        private void Start()
        {
            LoadAll();
        }

        public void Save()
        {
            string spellName = spellNameInput.text.Trim();
        
            if (spellName.Length == 0 || spellName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                Debug.LogWarning($"'{spellName}' is not a valid spell name.");
                return;
            }
            if (drawer.StrokesCount == 0)
            {
                Debug.LogWarning("Nothing drawn to save.");
                return;
            }
        
            GestureLoader.SaveToPersistentPath(drawer.GetStrokes(), spellName);

            drawer.ClearOnNextStroke = true;
            LoadAll();
        }

        /// Shows the glyph of the spell named in the input field.
        public void Load()
        {
            string spellName = spellNameInput.text.Trim();
            var template = _templates.Find(t => t.Name == spellName);
            if (template == null)
            {
                Debug.LogWarning($"No spell named '{spellName}'. Known: {string.Join(", ", _templates.Select(t => t.Name))}");
                return;
            }

            // Templates are centered on 0 with an RMS radius of 1, so scale them up to fit the drawing area
            Rect rect = drawer.rectTransform.rect;
            float size = rect.height * 0.2f;
            drawer.Show(template.Strokes.Select(s => s.Select(p => rect.center + p * size).ToArray()).ToArray());
            drawer.ClearOnNextStroke = true;
        }

        public void LoadAll()
        {
            _templates.Clear();
            _templates.AddRange(GestureLoader.LoadAll());

            Debug.Log($"Loaded {_templates.Count} templates.");
        }

        public void Recognize()
        {
            if (drawer.StrokesCount == 0)
            {
                Debug.LogWarning("Nothing drawn to recognize.");
                return;
            }

            var result = new GlyphRecognizer(_templates).Recognize(drawer.GetStrokes());
        
            Debug.Log("===== Recognition =====");
            foreach (var r in result.Ranking)
            {
                Debug.Log($"{r.Template.Name}:\nDist = {r.Distance} ; Angle = {r.Angle}");
            }
        
            Debug.Log(result.RecognizedGesture == null
                ? $"No spell has {drawer.StrokesCount} strokes."
                : $"Recognized '{result.RecognizedGesture.Name}', intent {result.Intent:F3}\n{string.Join("\n", result.Ranking)}");

            drawer.ClearOnNextStroke = true;
        }

        public void Clear()
        {
            drawer.Clear();
        }
    }
}
