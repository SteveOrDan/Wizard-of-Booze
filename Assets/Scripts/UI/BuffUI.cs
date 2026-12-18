using Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class BuffUI : MonoBehaviour
    {
        [SerializeField] private Image buffIcon;
        [SerializeField] private TextMeshProUGUI stacksText;
        [SerializeField] private Image timerImage;
        
        private float _duration;
        private float _progress;
        
        private ActiveBuff _buff;
        private int _shownStacks;
        
        public void SetUp(ActiveBuff buff)
        {
            _buff = buff;
            buffIcon.sprite = buff.Buff.icon;
        }
        
        private void Update()
        {
            if (_shownStacks != _buff.Stacks)
            {
                _shownStacks = _buff.Stacks;
                stacksText.gameObject.SetActive(_shownStacks > 1);
                stacksText.text = "x" + _shownStacks;
            }
            
            timerImage.fillAmount = _buff.IsPermanent ? 1f : _buff.Remaining / _buff.Duration;
        }
    }
}