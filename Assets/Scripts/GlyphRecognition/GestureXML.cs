using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using UnityEngine;

namespace GlyphRecognition
{
    public static class GestureXML
    {
        public static GlyphGesture ReadGestureFromXML(string xml) {

            using var xmlReader = XmlReader.Create(new StringReader(xml));
            
            return ReadGesture(xmlReader);
        }
    
        public static GlyphGesture ReadGestureFromFile(string fileName)
        {
            using var xmlReader = XmlReader.Create(fileName);
            
            return ReadGesture(xmlReader);
        }

        private static GlyphGesture ReadGesture(XmlReader xmlReader)
        {
            string gestureName = "";
            bool oriented = false;
            int declaredStrokes = -1;
            var strokes = new List<List<Vector2>>();
            
            while (xmlReader.Read())
            {
                if (xmlReader.NodeType != XmlNodeType.Element) continue;
                    
                switch (xmlReader.Name)
                {
                    case "Point":
                        if (strokes.Count == 0)
                        {
                            Debug.LogWarning($"Gesture '{gestureName}' has a point outside any stroke.");
                        }
                        else if (TryParseFloat(xmlReader["X"], out float x) && 
                                 TryParseFloat(xmlReader["Y"], out float y))
                        {
                            strokes[^1].Add(new Vector2(x, y));
                        }
                        else
                        {
                            Debug.LogWarning($"Gesture '{gestureName}' has a badly formatted point.");
                        }
                        
                        break;
                    
                    case "Stroke":
                        if (!TryParseInt(xmlReader["Index"], out int index) || index != strokes.Count)
                            Debug.LogWarning($"Gesture '{gestureName}': stroke {strokes.Count} has index '{xmlReader["Index"]}'.");
                    
                        strokes.Add(new List<Vector2>());
                    
                        break;
                        
                    case "Gesture":
                        gestureName = xmlReader["Name"] ?? "";
                        oriented = bool.TryParse(xmlReader["Oriented"], out bool o) && o;
                        if (!TryParseInt(xmlReader["StrokesCount"], out declaredStrokes))
                            Debug.LogWarning($"Gesture '{gestureName}' has a badly formatted strokes count.");
                        
                        break;
                }
            }
            
            if (declaredStrokes >= 0 && declaredStrokes != strokes.Count)
                Debug.LogWarning($"Gesture '{gestureName}' declares {declaredStrokes} strokes but has {strokes.Count}.");

            var raw = new Vector2[strokes.Count][];
            for (int i = 0; i < strokes.Count; i++)
                raw[i] = strokes[i].ToArray();

            return new GlyphGesture(gestureName, raw, oriented);
        }
    
        private static bool TryParseInt(string s, out int value)
        {
            value = 0;
            return s != null && int.TryParse(
                s.Replace(',', '.'),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value);
        }
    
        private static bool TryParseFloat(string s, out float value)
        {
            value = 0f;
            return s != null && float.TryParse(
                s.Replace(',', '.'),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value);
        }
    
        public static void WriteGesture(string gestureName, Vector2[][] strokes, string fileName, bool oriented = false)
        {
            var settings = new XmlWriterSettings { Indent = true, IndentChars = "\t" };
            using var writer = XmlWriter.Create(fileName, settings);
        
            writer.WriteStartDocument(true);
            writer.WriteStartElement("Gesture");
            writer.WriteAttributeString("Name", gestureName);
            writer.WriteAttributeString("StrokesCount", strokes.Length.ToString(CultureInfo.InvariantCulture));
            if (oriented) 
                writer.WriteAttributeString("Oriented", "true");
        
            for (int s = 0; s < strokes.Length; s++)
            {
                writer.WriteStartElement("Stroke");
                writer.WriteAttributeString("Index", s.ToString(CultureInfo.InvariantCulture));
            
                foreach (var p in strokes[s])
                {
                    writer.WriteStartElement("Point");
                    writer.WriteAttributeString("X", p.x.ToString(CultureInfo.InvariantCulture));
                    writer.WriteAttributeString("Y", p.y.ToString(CultureInfo.InvariantCulture));
                    writer.WriteEndElement();
                }
            
                writer.WriteEndElement(); // </Stroke>
            }
        
            writer.WriteEndElement(); // </Gesture>
            writer.WriteEndDocument();
        }
    }
}