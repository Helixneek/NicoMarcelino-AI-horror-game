using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AgateAIHorror.UI
{
    public class InteractionInfoUI : MonoBehaviour
    {
        [SerializeField] private GameObject _interactionInfoUI;
        [SerializeField] private TMP_Text _infoText;

        public void SetVisible(bool visible)
        {
            _interactionInfoUI?.SetActive(visible);
        }

        public void SetText(string text)
        {
            _infoText.SetText(text);
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_infoText.GetComponent<RectTransform>());
            Canvas.ForceUpdateCanvases();
        }
    }

}