using Spells;
using UnityEngine;

namespace Enemies
{
    public class ShooterEnemy : Enemy
    {
        [SerializeField] private float minDistanceFromPlayer = 5f;
        [SerializeField] private float maxDistanceFromPlayer = 9f;
        
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private float projectileSpeed = 6f;
        
        [SerializeField] private Transform muzzle;

        protected override Vector3 MoveDirection()
        {
            float distance = ToPlayer.magnitude;

            if (distance > maxDistanceFromPlayer) 
                return ToPlayer;
            
            if (distance < minDistanceFromPlayer) 
                return -ToPlayer;
            
            return Vector3.zero;
        }

        protected override void Update()
        {
            float distance = ToPlayer.magnitude;
            if (distance < minDistanceFromPlayer || distance > maxDistanceFromPlayer) 
                return;

            base.Update();

            if (CanAttack)
                Shoot();
        }

        private void Shoot()
        {
            AttackTimer = 0f;
            CanAttack = false;

            Instantiate(projectilePrefab, muzzle.position, Quaternion.LookRotation(ToPlayer))
                .Launch(ToPlayer, projectileSpeed, Attack.Value);
        }
        
        protected override void OnCollisionStay(Collision collision)
        {
            // Do nothing
        }
    }
}