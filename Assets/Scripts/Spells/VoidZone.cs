using Enemies;
using UnityEngine;

namespace Spells
{
    public class VoidZone : MonoBehaviour
    {
        private float _radius;
        private float _pullSpeed;
        private float _damagePerSecond;

        public void Open(float radius, float duration, float pullSpeed, float damagePerSecond)
        {
            _radius = radius;
            _pullSpeed = pullSpeed;
            _damagePerSecond = damagePerSecond;

            transform.localScale = new Vector3(1f, 0f, 1f) * (2f * radius) + Vector3.up;
            Destroy(gameObject, duration);
        }

        private void FixedUpdate()
        {
            foreach (Collider hit in Physics.OverlapSphere(transform.position, _radius))
            {
                if (!hit.TryGetComponent(out Enemy enemy))
                    continue;

                Vector3 toCenter = transform.position - enemy.transform.position;
                toCenter.y = 0f;

                enemy.AddVelocity(Vector3.ClampMagnitude(toCenter / Time.fixedDeltaTime, _pullSpeed));
                enemy.TakeDamage(_damagePerSecond * Time.fixedDeltaTime);
            }
        }
    }
}
