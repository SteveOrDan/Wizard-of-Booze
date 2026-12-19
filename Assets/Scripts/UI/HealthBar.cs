using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class HealthBar : MonoBehaviour
    {
        [Header("Base references")]
        [SerializeField] private TextMeshProUGUI healthText;
        [SerializeField] private Image baseFill;
        
        [Header("Trail settings")]
        [SerializeField] private Image trailFill;
        [SerializeField] private float holdTime = 0.5f;
        [SerializeField] private float drainSpeed = 1f;
        
        private float _maxHealth;
        private float _holdTimer;
        
        private void Awake()
        {
            enabled = false;
        }
        
        private void Update()
        {
            if ((_holdTimer -= Time.deltaTime) > 0f) 
                return;
            
            trailFill.fillAmount = Mathf.MoveTowards(trailFill.fillAmount, baseFill.fillAmount, drainSpeed * Time.deltaTime);
            if (Mathf.Approximately(trailFill.fillAmount, baseFill.fillAmount))
                enabled = false;
        }
        
        public void Setup(float maxHealth, bool initFull = true)
        {
            _maxHealth = maxHealth;
            baseFill.fillAmount = initFull ? 1f : 0f;
            
            if (trailFill != null)
                trailFill.fillAmount = baseFill.fillAmount;
            
            Set(baseFill.fillAmount * maxHealth);
        }
        
        public void Set(float health)
        {
            float health01 = Mathf.Clamp01(health / _maxHealth);
            healthText.text = $"{Mathf.CeilToInt(Mathf.Max(health, 0f))} / {_maxHealth:0}";
            
            if (trailFill != null)
            {
                if (health01 < baseFill.fillAmount)
                    _holdTimer = holdTime;
                else
                    trailFill.fillAmount = Mathf.Max(trailFill.fillAmount, health01);
                enabled = true;
            }
            
            baseFill.fillAmount = health01;
        }
    }
}