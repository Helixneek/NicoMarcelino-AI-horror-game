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

        public void SetVisible(bool visible)
        {
            _batteryLevelBar?.SetActive(visible);
        }

        public void UpdateBatteryUI(float value, float maxValue)
        {
            float fillAmount = value / maxValue;

            _batteryFill.fillAmount = fillAmount;
            Color color = _highBatteryColor;

            if(fillAmount <= _lowBatteryThreshold)
            {
                color = _mediumBatteryColor;
            }
            else if(fillAmount > _lowBatteryThreshold && fillAmount < _mediumBatteryThreshold)
            {
                color = _mediumBatteryColor;
            }

            _batteryFill.color = color;
        }
    }

}