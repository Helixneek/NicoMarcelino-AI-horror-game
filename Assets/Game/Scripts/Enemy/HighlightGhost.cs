using UnityEngine;
using UnityEngine.Events;

namespace AgateAIHorror.Enemy
{
    public class HighlightGhost : MonoBehaviour
    {
        [SerializeField] private float _maxDistance = 10f;
        [SerializeField] private float _dotThreshold = 1f;
        [SerializeField] private bool _autoActive;

        public UnityEvent OnSeeGhost;

        private bool _isActive;

        private void Awake()
        {
            _isActive = _autoActive;
        }

        public void SetActive(bool isActive)
        {
            _isActive = isActive;
        }

        private bool CheckIsPlayerSeeGhost()
        {
            Transform playerCamera = Camera.main.transform;
            Vector3 ghostDirection = (transform.position - playerCamera.position).normalized;

            // Calculate player and ghost direction compared to each other
            // 1 -> Same direction
            // 0 -> 90 deg tegak lurus
            // -1 -> Opposite direction
            float dotResult = Vector3.Dot(playerCamera.forward, ghostDirection);

            // If close to sejajar
            if(dotResult > _dotThreshold)
            {
                float distance = Vector3.Distance(playerCamera.position, transform.position);

                if(distance < _maxDistance)
                {
                    // Player is looking at ghost
                    return true;
                }
            }

            // Either player is not seeing the ghost within the dot threshold
            // Or the ghost is too far
            return false;
        }

        private void Update()
        {
            if(_isActive)
            {
                bool isPlayerSeeingGhost = CheckIsPlayerSeeGhost();
                if(isPlayerSeeingGhost)
                {
                    OnSeeGhost?.Invoke();
                    Destroy(this);
                }
            }
        }
    }
}
