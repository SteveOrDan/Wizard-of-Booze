using Player;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class DrinksUI : MonoBehaviour
    {
        [SerializeField] private Image[] drinkSprites = new Image[DrinksInventory.MAX_DRINK_SLOTS];

        public void SetSlot(int i, Sprite icon)
        {
            drinkSprites[i].sprite = icon;
            drinkSprites[i].gameObject.SetActive(true);
        }
        
        public void SetSlotEmpty(int i)
        {
            drinkSprites[i].gameObject.SetActive(false);
        }
    }
}