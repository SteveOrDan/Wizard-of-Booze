using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Player
{
    public class DrunknessManager : MonoBehaviour
    {
        [SerializeField] private Slider drunknessSlider;
        [SerializeField] private TextMeshProUGUI drunknessText;
        
        [SerializeField] private GameObject invertedControlsWarning;
        
        [SerializeField] private float timeToDecreaseOneUnit;
        [SerializeField] private float timeToStartDecreasing;
        [SerializeField] private float decreasingUnit = 0.01f;

        private float _timer;
        private bool _decreasing;

        public float Drunkness { get; private set; }

        private float _invertTimer;
        
        private Coroutine _randomControlsInverterCoroutine;

        private void Awake()
        {
            drunknessSlider.maxValue = 1f;
            drunknessSlider.value = Drunkness;
            drunknessText.text = (int)(Drunkness * 100f) + "%";
            
            invertedControlsWarning.SetActive(false);
        }
        
        private void Update()
        {
            _timer += Time.deltaTime;
            
            if (_decreasing && _timer >= timeToDecreaseOneUnit)
            {
                GainDrunkness(-decreasingUnit);
                _timer = 0f;
            }
            else if (!_decreasing && _timer >= timeToStartDecreasing)
            {
                _decreasing = true;
                _timer = 0f;
            }
        }

        public void GainDrunkness(float amount)
        {
            Drunkness = Mathf.Clamp(Drunkness + amount, 0f, 1f);
            
            drunknessSlider.value = Drunkness;
            drunknessText.text = (int)(Drunkness * 100f) + "%";

            if (amount > 0f)
            {
                InterruptDrunknessDecrease();
            }
            
            CheckDrunknessEffect();
        }

        public void InterruptDrunknessDecrease()
        {
            _decreasing = false;
            _timer = 0f;
        }

        private void CheckDrunknessEffect()
        {
            // With Drunkness > 0.4f, DrunkCursor handles that with GlyphDrawer
            
            if (Drunkness >= 0.6f)
            {
                // Apply after image
                
            }
            
            if (Drunkness >= 0.8f)
            {
                _randomControlsInverterCoroutine ??= StartCoroutine(RandomControlsInverter());
            }
            else
            {
                StopInvertingControls();
            }
            
            if (Drunkness >= 1f)
            {
                // Die
                
            }
        }

        private IEnumerator RandomControlsInverter()
        {
            PlayerInputManager input = PlayerInputManager.Instance;

            // Interrupts only when killing the coroutine
            while (true)
            {
                input.ControlsInverted = true;
                invertedControlsWarning.SetActive(true);

                yield return new WaitForSeconds(Random.Range(3f, 5f));

                input.ControlsInverted = false;
                invertedControlsWarning.SetActive(false);
            
                yield return new WaitForSeconds(Random.Range(30f, 60f));
            }
        }

        private void StopInvertingControls()
        {
            if (_randomControlsInverterCoroutine == null) 
                return;

            StopCoroutine(_randomControlsInverterCoroutine);
            _randomControlsInverterCoroutine = null;
            PlayerInputManager.Instance.ControlsInverted = false;
        }

        private void OnDisable() => StopInvertingControls();
    }
}