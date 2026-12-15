using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GlyphRecognition
{
    public static class GestureLoader
    {
        private const string PERSISTENT_GESTURES_PATH = "/Spells";
        private const string RESOURCES_GESTURES_PATH = "GestureSet/Spells";

        public static List<GlyphGesture> LoadAll()
        {
            List<GlyphGesture> gestures = new List<GlyphGesture>();
        
            gestures.AddRange(LoadFromResources());
            gestures.AddRange(LoadFromPersistentPath());
        
            return gestures;
        }
    
        public static List<GlyphGesture> LoadFromResources()
        {
            List<GlyphGesture> gestures = new List<GlyphGesture>();
        
            TextAsset[] gesturesXml = Resources.LoadAll<TextAsset>(RESOURCES_GESTURES_PATH);
			
            foreach (TextAsset gestureXml in gesturesXml)
                gestures.Add(GestureXML.ReadGestureFromXML(gestureXml.text));
        
            return gestures;
        }
    
        public static List<GlyphGesture> LoadFromPersistentPath()
        {
            List<GlyphGesture> gestures = new List<GlyphGesture>();
        
            string[] filePaths = Directory.GetFiles(Application.persistentDataPath + PERSISTENT_GESTURES_PATH, "*.xml");
        
            foreach (string filePath in filePaths)
                gestures.Add(GestureXML.ReadGestureFromFile(filePath));
        
            return gestures;
        }
    
        public static void SaveToPersistentPath(Vector2[][] strokes, string gestureName, bool oriented = false)
        {
            string folder = Application.persistentDataPath + PERSISTENT_GESTURES_PATH;
            Directory.CreateDirectory(folder);
        
            string fileName = $"{Application.persistentDataPath}{PERSISTENT_GESTURES_PATH}/{gestureName}.xml";

            GestureXML.WriteGesture(gestureName, strokes, fileName, oriented);
        
            Debug.Log($"Saved '{gestureName}' to {folder}");
        }
    
        // TODO: Create a loader based on the name or a key
    }
}