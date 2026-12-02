using UnityEngine;
using UnityEngine.UI;

namespace AgateAIHorror.UI
{
    public class StaminaUI : MonoBehaviour
    {
        [SerializeField] private GameObject _staminaBar;
        [SerializeField] private Image _staminaFill;

        public void SetVisible(bool visible)
        {
            _staminaBar?.SetActive(visible);
        }

        public void SetStamina(float value, float maxValue)
        {
            if(_staminaFill != null)
            {
                _staminaFill.fillAmount = value / maxValue;
            }
        }
    }

}