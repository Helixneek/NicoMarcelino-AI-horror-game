using UnityEngine;

namespace AgateAIHorror.UI
{
    public class DisplayCursor : MonoBehaviour
    {
        public void ShowCursor()
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }
}
