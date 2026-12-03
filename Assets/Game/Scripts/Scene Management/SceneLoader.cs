using UnityEngine;
using UnityEngine.SceneManagement;

namespace AgateAIHorror.Core
{
    public class SceneLoader : MonoBehaviour
    {
        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        public void Exit()
        {
            Application.Quit();
        }
    }
}
