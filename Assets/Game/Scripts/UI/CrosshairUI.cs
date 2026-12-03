using UnityEngine;
using UnityEngine.UI;

namespace AgateAIHorror.UI
{
    public class CrosshairUI : MonoBehaviour
    {
        [SerializeField] private Color _normalColor = Color.white;
        [SerializeField] private Color _highlightColor = Color.white;
        [SerializeField] private Image _crosshairImage;

        public void SetHighlight(bool value)
        {
            _crosshairImage.color = value ? _highlightColor : _normalColor;
        }
    }
}
