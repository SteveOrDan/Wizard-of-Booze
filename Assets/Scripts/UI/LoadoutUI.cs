using Player;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class LoadoutUI : MonoBehaviour
    {
        [SerializeField] private Image[] loadoutSprites = new Image[4];
        
        public void SetLoadout(Sprite[] spellSprites)
        {
            for (int i = 0; i < SpellCaster.MAX_SPELL_SLOTS; i++)
            {
                if (spellSprites[i] != null)
                {
                    loadoutSprites[i].gameObject.SetActive(true);
                    loadoutSprites[i].sprite = spellSprites[i];
                }
                else
                {
                    loadoutSprites[i].gameObject.SetActive(false);
                }
            }
        }
    }
}