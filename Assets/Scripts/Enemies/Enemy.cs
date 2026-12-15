using System;
using Enemies.ScriptableObjects;
using Player;
using UnityEngine;

namespace Enemies
{
    [RequireComponent(typeof(Rigidbody))]
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private Transform graphics;
        [SerializeField] private float turnSmoothTime = 0.1f;
        private float _turnSmoothVelocity;

        private Rigidbody _rb;
        private Transform _player;
        private Vector3 _addedVelocity;
        
        private Stat _maxHealth;
        private float _health;
        private Stat _attack;
        private Stat _speed;
        private Stat _attackSpeed;

        private float _attackTimer;
        private bool _canAttack;
        
        private bool _initialized;
        
        public event Action<Enemy> OnDeath;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        public void SetUp(Transform player, EnemyScrObj scrObj)
        {
            _attackTimer = 0f;
            _canAttack = false;
            _addedVelocity = Vector3.zero;
            
            _player = player;

            _maxHealth = new Stat(scrObj.maxHealth);
            _health = _maxHealth.Value;
            _attack = new Stat(scrObj.attack);
            _speed = new Stat(scrObj.speed);
            _attackSpeed = new Stat(scrObj.attackSpeed);
            
            _initialized = true;
        }

        private void Update()
        {
            if (_attackTimer < 1f / _attackSpeed.Value)
            {
                _attackTimer += Time.deltaTime;

                if (_attackTimer >= 1f / _attackSpeed.Value)
                {
                    _canAttack = true;
                }
            }
        }
        
        private void FixedUpdate()
        {
            if (!_initialized) 
                return;

            Vector3 toPlayer = _player ? _player.position - _rb.position : Vector3.zero;
            toPlayer.y = 0f;
            _rb.linearVelocity = toPlayer.normalized * _speed.Value + _addedVelocity;
            _addedVelocity = Vector3.zero;
            
            float targetAngle = Mathf.Atan2(toPlayer.x, toPlayer.z) * Mathf.Rad2Deg;
            float angle = Mathf.SmoothDampAngle(graphics.eulerAngles.y, targetAngle, ref _turnSmoothVelocity, turnSmoothTime);
            graphics.rotation = Quaternion.Euler(0f, angle, 0f);
        }

        /// Pushes the enemy for one physics step, on top of its own movement
        public void AddVelocity(Vector3 velocity) => _addedVelocity += velocity;

        public void TakeDamage(float amount)
        {
            if (_health <= 0f) return; // Guard for object pooling
            
            _health -= amount;
            
            if (_health <= 0f)
            {
                Die();
            }
        }

        private void Die()
        {
            _initialized = false;
            
            OnDeath?.Invoke(this);
        }
        
        private void OnCollisionStay(Collision collision)
        {
            if (!_canAttack || !collision.gameObject.TryGetComponent(out PlayerStats player)) 
                return;
            
            player.TakeDamage(_attack.Value);
            _attackTimer = 0;
            _canAttack = false;
        }
    }
}
