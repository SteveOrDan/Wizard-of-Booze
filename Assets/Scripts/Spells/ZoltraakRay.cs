using Enemies;
using UnityEngine;

namespace Spells
{
    public class ZoltraakRay : MonoBehaviour
    {
        private Vector3 _halfExtents;
        private float _damagePerSecond;

        public void Fire(Vector3 origin, Vector3 direction, float length, float width, float duration, float damagePerSecond)
        {
            _halfExtents = new Vector3(width / 2f, 1f, length / 2f);
            _damagePerSecond = damagePerSecond;

            // The prefab is centered, so half the length ahead makes it start at the origin
            transform.SetPositionAndRotation(origin + direction * (length / 2f), Quaternion.LookRotation(direction));
            transform.localScale = new Vector3(width, 1f, length);
            Destroy(gameObject, duration);
            
            foreach (Collider hit in Physics.OverlapBox(transform.position, _halfExtents, transform.rotation))
            {
                if (hit.TryGetComponent(out Enemy enemy))
                    enemy.TakeDamage(_damagePerSecond);
            }
        }
    }
}
