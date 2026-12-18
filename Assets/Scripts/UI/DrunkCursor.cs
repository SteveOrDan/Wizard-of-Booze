using Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UI
{
    [DefaultExecutionOrder(-2000)]
    public class DrunkCursor : MonoBehaviour
    {
        [SerializeField] private DrunknessManager drunknessManager;

        [SerializeField] private float minDrunknessForWobble = 0.4f;
    
        [SerializeField] private float amplitude = 60f;
        [SerializeField] private float frequency = 1.5f;
        [SerializeField] private float wobbleLength = 120f;

        private float _phase;
        private Vector2 _lastPointer;

        public Vector2 ScreenPosition { get; private set; }

        private void OnEnable() => Cursor.visible = false;
        private void OnDisable() => Cursor.visible = true;

        private void Update()
        {
            if (Pointer.current == null) 
                return;

            Vector2 pointer = Pointer.current.position.ReadValue();
            float canvasScale = transform.lossyScale.x;

            _phase += Time.unscaledDeltaTime * frequency
                      + Vector2.Distance(pointer, _lastPointer) / (wobbleLength * canvasScale);
            _lastPointer = pointer;

            float drunkness = drunknessManager.Drunkness;
            float strength = drunkness < minDrunknessForWobble ? 0f : 2f * amplitude * canvasScale * drunkness * drunkness;
            Vector2 noise = new(Mathf.PerlinNoise(_phase, 0.3f) - 0.5f, Mathf.PerlinNoise(_phase, 57.7f) - 0.5f);

            ScreenPosition = pointer + noise * strength;
            transform.position = ScreenPosition;
        }
    }
}