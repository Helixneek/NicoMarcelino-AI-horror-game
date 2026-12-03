using AgateAIHorror.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AgateAIHorror.Core
{
    public class GameOverEvent : GameEventBase
    {
        [SerializeField] private GameObject _gameOverUI;
        [SerializeField] private bool _showGameOverUI;
        [SerializeField] private string _gameOverSceneName = "LoseScreen";

        public override void Trigger()
        {
            PlayerCharacter player = FindAnyObjectByType<PlayerCharacter>();

            if(player != null)
            {
                player.OnDeath();
                
                if(_showGameOverUI)
                {
                    _gameOverUI?.SetActive(true);
                }

                SceneManager.LoadScene(_gameOverSceneName);
            }

            base.Trigger();
        }

        public override void Finish()
        {
            base.Finish();
        }
    }
}
