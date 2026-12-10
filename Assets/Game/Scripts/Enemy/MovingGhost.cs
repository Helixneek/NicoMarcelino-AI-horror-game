using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace AgateAIHorror.Enemy
{
    public class MovingGhost : MonoBehaviour
    {
        [SerializeField] private List<Vector3> _destinations = new();
        [SerializeField] private float _moveSpeed = 1f;
        [SerializeField] private float _distanceTolerance = 0.1f; // How close to the destination before its considered complete
        [SerializeField] private bool _autoNextDestination;
        [SerializeField] private bool _playOnAwake = true;

        public UnityEvent OnStartMoving, OnReachDestination, OnReachAllDestination;

        private int _destinationIndex;
        private Coroutine _moveCoroutine;

        private void Start()
        {
            if (_playOnAwake) MovetoNextDestination();
        }


        public void MovetoNextDestination()
        {
            if(_destinations.Count > 0 && _destinations.Count >= _destinationIndex)
            {
                if(_moveCoroutine != null)
                {
                    StopCoroutine(_moveCoroutine);
                    _moveCoroutine = null;
                }

                OnStartMoving?.Invoke();
                _moveCoroutine = StartCoroutine(MoveToTarget(_destinations[_destinationIndex]));
                _destinationIndex++;
            }
            else
            {
                OnReachAllDestination?.Invoke();
                Destroy(this);
            }
        }

        public void RotateToDestination()
        {
            if (_destinations.Count > 0 && _destinations.Count > _destinationIndex)
            {
                transform.LookAt(_destinations[_destinationIndex]);
            }
        }

        private IEnumerator MoveToTarget(Vector3 target)
        {
            RotateToDestination();

            // While distance is still above tolerance
            while(Vector3.Distance(transform.position, target) > _distanceTolerance)
            {
                // Move towards destination
                transform.position = Vector3.MoveTowards(transform.position, target, _moveSpeed * Time.deltaTime);
                yield return null;
            }

            // Snap ghost to target
            transform.position = target;
            OnReachDestination?.Invoke();

            if(_autoNextDestination)
            {
                MovetoNextDestination();
            }
            else
            {
                if(_destinationIndex >= _destinations.Count)
                {
                    OnReachAllDestination?.Invoke();
                    Destroy(this);
                }
            }
        }
    }

}