using UnityEngine;

namespace Spells
{
    public class Projectile : MonoBehaviour
    {
        private bool _active = false;
        
        private void Update()
        {
            if (!_active)
                return;
            
            Move();
        }

        public void Launch()
        {
            
        }

        private void Move()
        {
            
        }
    }
}