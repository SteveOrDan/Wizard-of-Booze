using UnityEngine;

namespace Spells
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float lifetime = 10f;

        private Vector3 _velocity;
        private float _damage;

        public void Launch(Vector3 direction, float speed, float damage)
        {
            _velocity = direction.normalized * speed;
            _damage = damage;
            
            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            transform.position += _velocity * Time.deltaTime;
        }
        
        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(_damage);
                
                Destroy(gameObject);
            }
        }
    }
}
