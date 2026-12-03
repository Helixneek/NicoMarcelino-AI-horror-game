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
        [SerializeField] private InteractionInfoUI _interactionInfoUI;
        [SerializeField] private CrosshairUI _crosshairUI;
 
        public static HUDManager Instance => _instance;
        public StaminaUI StaminaUI => _staminaUI;
        public BatteryLevelUI BatteryLevelUI => _batteryLevelUI;
        public InteractionInfoUI InteractionInfoUI => _interactionInfoUI;
        public CrosshairUI CrosshairUI => _crosshairUI;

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
