using Unity.VisualScripting;
using UnityEngine;

namespace AgateAIHorror.UI
{
    public class HUDManager : MonoBehaviour
    {
        private static HUDManager _instance;

        [Header("Components")]
        [SerializeField] private StaminaUI _staminaUI;
        [SerializeField] private BatteryLevelUI _batteryLevelUI;

        public static HUDManager Instance => _instance;
        public StaminaUI StaminaUI => _staminaUI;
        public BatteryLevelUI BatteryLevelUI => _batteryLevelUI;

        private void Awake()
        {
            if( _instance != null )
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
        }
    }
}
