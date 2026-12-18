using Player;
using UnityEngine;

namespace Drinks
{
    public class DrinkPickup : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        
        private DrinkScrObj _scrObj;
        
        public void SetUp(DrinkScrObj scrObj)
        {
            _scrObj = scrObj;
            spriteRenderer.sprite = scrObj.drinkSprite;
            
            if (Camera.main != null) 
                transform.rotation = Camera.main.transform.rotation;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out DrinksInventory inventory) && inventory.TryAdd(_scrObj))
                Destroy(gameObject);
        }
    }
}