using Drinks;
using UI;
using UnityEngine;

namespace Player
{
    public class DrinksInventory : MonoBehaviour
    {
        public const int MAX_DRINK_SLOTS = 3;
        
        [SerializeField] PlayerStats playerStats;
        [SerializeField] private DrunknessManager drunknessManager;
        [SerializeField] private DrinksUI drinksUI;
        
        private readonly DrinkScrObj[] _drinks = new DrinkScrObj[MAX_DRINK_SLOTS];
        
        private void Start() => PlayerInputManager.Instance.DrinkPressed += Drink;
        private void OnDestroy() => PlayerInputManager.Instance.DrinkPressed -= Drink;
        
        private void Awake()
        {
            for (int i = 0; i < MAX_DRINK_SLOTS; i++)
                drinksUI.SetSlotEmpty(i);
        }
        
        public bool TryAdd(DrinkScrObj drink)
        {
            for (int i = 0; i < MAX_DRINK_SLOTS; i++)
            {
                if (_drinks[i] != null)
                    continue;
                
                _drinks[i] = drink;
                drinksUI.SetSlot(i, drink.drinkSprite);
                
                return true;
            }
            
            return false;
        }
        
        private void Drink(int i)
        {
            if (_drinks[i] == null)
                return;
            
            drunknessManager.GainDrunkness(_drinks[i].drunkness);
            playerStats.ApplyBuff(_drinks[i], _drinks[i].buff, _drinks[i].duration);
            
            _drinks[i] = null;
            drinksUI.SetSlotEmpty(i);
        }
    }
}