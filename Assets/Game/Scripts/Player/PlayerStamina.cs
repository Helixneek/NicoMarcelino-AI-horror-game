using AgateAIHorror.UI;
using System.Collections;
using TMPro;
using UnityEngine;

namespace AgateAIHorror.Player
{
    public class PlayerStamina : MonoBehaviour
    {
        [SerializeField] private float _maxStamina = 100f;
        [SerializeField] private float _sprintStaminaCost = 20f;
        [SerializeField] private float _staminaRegenRate = 10f;

        [SerializeField] private PlayerCharacterMovement _characterMovement;
        [SerializeField] private AudioSource _breathingAudio;

        [Header("Debug")]
        [SerializeField] private TMP_Text debug_staminaText;

        private float _currentStamina;
        private Coroutine _stopRegenStaminaCoroutine;
        private bool _isWaitingRegenStamina;

        private void Start()
        {
            _currentStamina = _maxStamina;
            HUDManager.Instance.StaminaUI.SetStamina(_currentStamina, _maxStamina);
        }

        public void CalculateStamina()
        {
            // Check if currently sprinting
            if (_characterMovement.IsSprinting)
            {
                // Interrupt ongoing coroutine
                if(_stopRegenStaminaCoroutine != null)
                {
                    StopCoroutine(_stopRegenStaminaCoroutine);
                    _stopRegenStaminaCoroutine = null;
                }

                _isWaitingRegenStamina = false;

                // If there is stamina left, reduce it based on cost and time spent sprinting
                if (_currentStamina > 0)
                {
                    _currentStamina -= _sprintStaminaCost * Time.deltaTime;
                }
                else
                {
                    _characterMovement.SetSprint(false);
                }
            }
            else
            {
                if(_currentStamina < _maxStamina)
                {
                    // Stamina regen
                    _currentStamina += _staminaRegenRate * Time.deltaTime;
                }
                else if(!_isWaitingRegenStamina)
                {
                    _stopRegenStaminaCoroutine = StartCoroutine(StopRegenStaminaWait());
                    _isWaitingRegenStamina = true;
                }
            }

            _currentStamina = Mathf.Clamp(_currentStamina, 0, _maxStamina);
            HUDManager.Instance.StaminaUI.SetStamina(_currentStamina, _maxStamina);

            _breathingAudio.volume = 1 - (_currentStamina / _maxStamina);
        }

        private void Update()
        {
            CalculateStamina();
            Debug_UpdateStaminaText();
        }

        private IEnumerator StopRegenStaminaWait()
        {
            // Delay hiding
            yield return new WaitForSeconds(1f);

            HUDManager.Instance.StaminaUI.SetVisible(false);
        }


        #region DEBUG
        private void Debug_UpdateStaminaText()
        {
            if (debug_staminaText == null) return;
            debug_staminaText.SetText($"Stamina: {_currentStamina:F1}/{_maxStamina:F1}");
        }

        #endregion
    }

}