using UnityEngine;

namespace Enemies
{
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private Transform graphics;
        [SerializeField] private float turnSmoothTime = 0.1f;
        private float _turnSmoothVelocity;
        
        private Transform _player;
        private float _speed;

        private bool _active;

        public void SetUp(Transform player, float speed)
        {
            _player = player;
            _speed = speed;
            
            _active = true;
        }

        private void Update()
        {
            if (!_active || _player == null) 
                return;

            Move();
        }

        private void Move()
        {
            Vector3 direction = (_player.position - transform.position).normalized;
            direction.y = 0;
            
            transform.Translate(direction * (_speed * Time.deltaTime));
                
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            float angle = Mathf.SmoothDampAngle(graphics.eulerAngles.y, targetAngle, ref _turnSmoothVelocity, turnSmoothTime);
            graphics.rotation = Quaternion.Euler(0f, angle, 0f);
        }
    }
}
