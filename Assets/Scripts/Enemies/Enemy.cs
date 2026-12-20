using System;
using Enemies.ScriptableObjects;
using Player;
using Spells;
using UnityEngine;

namespace Enemies
{
    [RequireComponent(typeof(Rigidbody))]
    public class Enemy : MonoBehaviour, IDamageable
    {
        [SerializeField] protected Transform graphics;
        [SerializeField] protected float turnSmoothTime = 0.1f;
        private float _turnSmoothVelocity;

        private Rigidbody _rb;
        private Transform _player;
        private Vector3 _addedVelocity;

        private Stat _maxHealth;
        private float _health;
        protected Stat Attack;
        private Stat _speed;
        private Stat _attackSpeed;

        protected float AttackTimer;
        protected bool CanAttack;

        private bool _initialized;
        
        private DamagePopupsManager _damagePopupsManager;
        
        public event Action<Enemy> OnDeath;

        protected void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        public void SetUp(Transform player, EnemyScrObj scrObj, DamagePopupsManager damagePopupsManager)
        {
            AttackTimer = 0f;
            CanAttack = false;
            _addedVelocity = Vector3.zero;
            _damagePopupsManager = damagePopupsManager;
            
            _player = player;

            _maxHealth = new Stat(scrObj.maxHealth);
            _health = _maxHealth.Value;
            Attack = new Stat(scrObj.attack);
            _speed = new Stat(scrObj.speed);
            _attackSpeed = new Stat(scrObj.attackSpeed);
            
            _initialized = true;
        }

        protected virtual void Update()
        {
            if (AttackTimer < 1f / _attackSpeed.Value)
            {
                AttackTimer += Time.deltaTime;

                if (AttackTimer >= 1f / _attackSpeed.Value)
                {
                    CanAttack = true;
                }
            }
        }
        
        protected void FixedUpdate()
        {
            if (!_initialized) 
                return;

            Move();
        }

        private void Move()
        {
            Vector3 moveDir = MoveDirection();
            _rb.linearVelocity = moveDir.normalized * _speed.Value + _addedVelocity;
            _addedVelocity = Vector3.zero;
            
            float targetAngle = Mathf.Atan2(ToPlayer.x, ToPlayer.z) * Mathf.Rad2Deg;
            float angle = Mathf.SmoothDampAngle(graphics.eulerAngles.y, targetAngle, ref _turnSmoothVelocity, turnSmoothTime);
            graphics.rotation = Quaternion.Euler(0f, angle, 0f);
        }

        protected virtual Vector3 MoveDirection() => ToPlayer;

        protected Vector3 ToPlayer
        {
            get
            {
                Vector3 direction = _player ? _player.position - _rb.position : Vector3.zero;
                direction.y = 0f;

                return direction;
            }
        }

        /// Pushes the enemy for one physics step, on top of its own movement
        public void AddVelocity(Vector3 velocity) => _addedVelocity += velocity;

        public void TakeDamage(float amount)
        {
            if (_health <= 0f) return; // Guard for object pooling
            
            _health -= amount;
            _damagePopupsManager.Damage(this, amount);
            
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
        
        protected virtual void OnCollisionStay(Collision collision)
        {
            if (!CanAttack || !collision.gameObject.TryGetComponent(out PlayerStats player)) 
                return;
            
            player.TakeDamage(Attack.Value);
            AttackTimer = 0;
            CanAttack = false;
        }
    }
}
