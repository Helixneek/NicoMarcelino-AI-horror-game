using UnityEngine;
using UnityEngine.UI;

namespace AgateAIHorror.UI 
{
    public class BatteryLevelUI : MonoBehaviour
    {
        [SerializeField] private GameObject _batteryLevelBar;
        [SerializeField] private Image _batteryFill;
        [SerializeField] private Color _highBatteryColor;
        [SerializeField] private Color _mediumBatteryColor;
        [SerializeField] private Color _lowBatteryColor;
        [SerializeField] private float _lowBatteryThreshold = 0.25f;
        [SerializeField] private float _mediumBatteryThreshold = 0.5f;

        private void FixedUpdate()
        {
            if (_batteryFill != null && _batteryFill.isActiveAndEnabled) UpdateColor();
        }

        public void SetVisible(bool visible)
        {
            _batteryLevelBar?.SetActive(visible);
        }

        public void UpdateBatteryUI(float value, float maxValue)
        {
            float fillAmount = value / maxValue;

            _batteryFill.fillAmount = fillAmount;
        }

        private void UpdateColor()
        {
            Color color = _highBatteryColor;

            if (_batteryFill.fillAmount <= _lowBatteryThreshold)
            {
                color = _lowBatteryColor;
            }
            else if (_batteryFill.fillAmount > _lowBatteryThreshold && _batteryFill.fillAmount < _mediumBatteryThreshold)
            {
                color = _mediumBatteryColor;
            }

            _batteryFill.color = color;
        }
    }

}