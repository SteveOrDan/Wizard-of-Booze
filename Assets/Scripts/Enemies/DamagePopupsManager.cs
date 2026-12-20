using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;

namespace Enemies
{
    public class DamagePopupsManager : MonoBehaviour
    {
        [SerializeField] private TextMeshPro damagePopupPrefab;
        [SerializeField] private Transform damageParent;
        [Space]
        [SerializeField] private AnimationCurve trajectoryCurve;
        [SerializeField] private float trajectoryDuration;
        [Space]
        [SerializeField] private AnimationCurve zoomInCurve;
        [SerializeField] private float zoomInDuration;
        [Space]
        [SerializeField] private AnimationCurve sumPopCurve;
        [SerializeField] private float popDuration;
        [Space]
        [SerializeField] private float maxSpawnAngle;
        [SerializeField] private float minSpawnDistance;
        [SerializeField] private float maxSpawnDistance;
        [Space]
        [SerializeField] private float mergeWindow;
        [SerializeField] private float fadeDuration;
        [SerializeField] private float headHeight = 2f; // TODO: Could just put a pubic transform in the Enemy for the head pos
        
        private ObjectPool<TextMeshPro> _damagePopupPool;

        private class Popup
        {
            public TextMeshPro Text;
            public Enemy Target;
            public float Total;
            
            public float Spawned;
            public float LastHit;
            public float LastAdd;
            public Vector3 Anchor;
            public Vector3 Offset;
        }

        private readonly Dictionary<Enemy, Popup> _merging = new ();
        private readonly List<Popup> _active = new ();
        private Transform _camera;
        
        private void Awake()
        {
            _damagePopupPool = new ObjectPool<TextMeshPro>(
                createFunc: () =>
                {
                    TextMeshPro popup = Instantiate(damagePopupPrefab, damageParent);
                    
                    return popup;
                },
                actionOnGet: p =>
                {
                    p.transform.rotation = _camera.rotation;
                    p.gameObject.SetActive(true);
                },
                actionOnRelease: p =>
                {
                    p.gameObject.SetActive(false);
                }
            );

            if (Camera.main != null)
                _camera = Camera.main.transform;
        }

        private void Update()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                Popup popup = _active[i];
                
                float sinceSpawn = Time.time - popup.Spawned;
                float sinceHit = Time.time - popup.LastHit;
                float sinceAdd = Time.time - popup.LastAdd;
            
                bool following = _merging.TryGetValue(popup.Target, out var current) && current == popup;
                if (following)
                    popup.Anchor = popup.Target.transform.position + Vector3.up * headHeight;
                
                popup.Text.transform.position = popup.Anchor + popup.Offset * trajectoryCurve.Evaluate(sinceSpawn / trajectoryDuration);
            
                popup.Text.transform.localScale = 
                    Vector3.one * 
                    (zoomInCurve.Evaluate(sinceSpawn / zoomInDuration) 
                     * sumPopCurve.Evaluate(sinceAdd / popDuration));
            
                if (sinceHit < mergeWindow)
                    continue;
                
                if (following)
                    _merging.Remove(popup.Target);
                
                float fade = (sinceHit - mergeWindow) / fadeDuration;
                popup.Text.alpha = 1f - fade;
                
                if (fade < 1f)
                    continue;
                
                _damagePopupPool.Release(popup.Text);
                _active.RemoveAt(i);
            }
        }

        public void Damage(Enemy target, float damage)
        {
            if (_merging.TryGetValue(target, out var popup))
            {
                popup.Total += damage;
                
                // Count the damage add only when the last one ended
                if (Time.time - popup.LastAdd >= popDuration)
                    popup.LastAdd = Time.time;
            }
            else
            {
                popup = new Popup
                {
                    Text = _damagePopupPool.Get(),
                    Target = target,
                    Total = damage,
                    Spawned = Time.time,
                    LastAdd = Time.time - popDuration, // To avoid playing the pop at the start of the animation
                    Anchor = target.transform.position + Vector3.up * headHeight,
                    Offset = RandomOffset()
                };
                popup.Text.alpha = 1f;
                _merging[target] = popup;
                _active.Add(popup);
            }
            
            popup.LastHit = Time.time;
            popup.Text.SetText("{0}", Mathf.CeilToInt(popup.Total));
        }

        private Vector3 RandomOffset()
        {
            float angle = Random.Range(-maxSpawnAngle, maxSpawnAngle) * Mathf.Deg2Rad;
            Vector3 dir = Mathf.Cos(angle) * _camera.up + Mathf.Sin(angle) * _camera.right;
            
            return dir * Random.Range(minSpawnDistance, maxSpawnDistance);
        }
        
        public void Forget(Enemy enemy) => _merging.Remove(enemy);
    }
}