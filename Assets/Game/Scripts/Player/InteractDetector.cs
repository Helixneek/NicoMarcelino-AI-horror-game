using AgateAIHorror.Interactable;
using AgateAIHorror.UI;
using UnityEngine;

namespace AgateAIHorror.Player
{
    public class InteractDetector : MonoBehaviour
    {
        [SerializeField] private PlayerCharacter _player;
        [SerializeField] private float _detectorDistance = 2f;
        [SerializeField] private Vector3 _detectorBoxSize = Vector3.one;
        [SerializeField] private LayerMask _interactableLayer;
        [SerializeField] private LayerMask _blockingLayer;

        private IInteractable _currentDetectedInteractable;
        private bool _isInteracting;

        public bool Enabled { get; private set; } = true;

        public void SetEnabled(bool enabled)
        {
            Enabled = enabled;
        }

        private void Update()
        {
            UpdateDetection();
        }

        private void UpdateDetection()
        {
            if(_isInteracting)
            {
                _isInteracting = false;
                return;
            }

            if(!Enabled)
            {
                _currentDetectedInteractable = null;
                return;
            }

            Transform cameraTransform = Camera.main.transform;

            //bool isDetectingInteractable = Physics.BoxCast(cameraTransform.position,
            //                                                _detectorBoxSize * 0.5f,
            //                                                cameraTransform.forward,
            //                                                out RaycastHit hit,
            //                                                Quaternion.identity,
            //                                                _detectorDistance,
            //                                                _interactableLayer);

            if(TryDetectInteractable(out IInteractable interactable, out RaycastHit hit))
            {
                if(interactable != null)
                {
                    _currentDetectedInteractable = interactable;

                    HUDManager.Instance.InteractionInfoUI.SetText(_currentDetectedInteractable.Name);
                    HUDManager.Instance.InteractionInfoUI.SetVisible(true);

                    HUDManager.Instance.CrosshairUI.SetHighlight(true);
                }
            }
            else
            {
                HUDManager.Instance.InteractionInfoUI.SetVisible(false);
                HUDManager.Instance.CrosshairUI.SetHighlight(false);

                _currentDetectedInteractable = null;
            }
        }

        public void Interact()
        {
            if(_currentDetectedInteractable != null && Enabled)
            {
                _currentDetectedInteractable.Interact(_player);
                _currentDetectedInteractable = null;
                _isInteracting = true;

                HUDManager.Instance.InteractionInfoUI.SetVisible(false);
                // Hide croshair during interaction
                HUDManager.Instance.CrosshairUI.SetHighlight(false);
            }
        }

        private bool TryDetectInteractable(out IInteractable interactable, out RaycastHit hitInfo)
        {
            Transform cameraTransform = Camera.main.transform;
            interactable = null;
            hitInfo = default;
            float fallbackDistance = _detectorDistance;

            // 1st center raycast for tiny items
            RaycastHit[] rayHits = Physics.RaycastAll(
                                            cameraTransform.position,
                                            cameraTransform.forward,
                                            _detectorDistance,
                                            _interactableLayer | _blockingLayer);

            System.Array.Sort(rayHits, (a, b) => a.distance.CompareTo(b.distance));

            IInteractable firstDoorHit = null;
            RaycastHit firstDoorRaycast = default;

            foreach(RaycastHit rayHit in rayHits)
            {
                if(!TryGetValidInteractable(rayHit.collider, out IInteractable candidate))
                {
                    // Hit a solid body on blocking layer
                    fallbackDistance = Mathf.Clamp(rayHit.distance, 0, _detectorDistance);
                    break;
                }

                if(candidate is IPickable)
                {
                    interactable = candidate;
                    hitInfo = rayHit;
                    return true;
                }

                if(candidate is Door door)
                {
                    if(door.IsOpen)
                    {
                        firstDoorHit = candidate;
                        firstDoorRaycast = rayHit;
                    }
                    else
                    {
                       interactable = candidate;
                       hitInfo = rayHit;
                       return true;
                    }
                }
            }

            if(firstDoorHit != null)
            {
                interactable = firstDoorHit;
                hitInfo = firstDoorRaycast;
                return true;
            }

            // Fallback: boxcast
            RaycastHit[] hits = Physics.BoxCastAll(cameraTransform.position,
                                                            _detectorBoxSize * 0.5f,
                                                            cameraTransform.forward,
                                                            cameraTransform.rotation,
                                                            fallbackDistance,
                                                            _interactableLayer);
            

            // Sort closest interactable to crosshair
            float bestScore = float.MaxValue;
            IInteractable bestInteractable = null;
            RaycastHit bestHit = default;

            foreach(RaycastHit hit in hits)
            {
                if (!TryGetValidInteractable(hit.collider, out IInteractable candidate)) continue;

                Vector3 targetPoint = hit.distance > 0f ? hit.point : hit.collider.bounds.center;
                Vector3 toTarget = (targetPoint - cameraTransform.position).normalized;

                if (Vector3.Dot(cameraTransform.forward, toTarget) <= 0f) continue;

                float score = 1f - Vector3.Dot(cameraTransform.forward, toTarget);

                if(score < bestScore)
                {
                    bestScore = score;
                    bestInteractable = candidate;
                    bestHit = hit;
                }
            }

            interactable = bestInteractable;
            hitInfo = bestHit;

            return interactable != null;
        }

        private bool TryGetValidInteractable(Collider col, out IInteractable interactable)
        {
            interactable = null;
            if (col == null) return false;

            if (((1 << col.gameObject.layer) & _interactableLayer) == 0) return false;

            IInteractable candidate = col.GetComponentInParent<IInteractable>();
            if (candidate == null) return false;

            if (candidate is Behaviour behavior && !behavior.isActiveAndEnabled) return false;

            interactable = candidate;
            return true;
        }

        private void OnDrawGizmosSelected()
        {
            if (!Enabled || Camera.main == null) return;

            Transform cameraTransform = Camera.main.transform;

            bool hasHit = TryDetectInteractable(out IInteractable interactable, out RaycastHit hit);
            //bool isDetectingInteractable = Physics.BoxCast(cameraTransform.position,
            //                                                _detectorBoxSize * 0.5f,
            //                                                cameraTransform.forward,
            //                                                out RaycastHit hit,
            //                                                Quaternion.identity,
            //                                                _detectorDistance,
            //                                                _interactableLayer);

            Gizmos.color = hasHit ? Color.green : Color.red;
            float distance = hasHit ? hit.distance : _detectorDistance;
            Vector3 boxCenter = cameraTransform.position + cameraTransform.forward * distance;

            Gizmos.DrawLine(cameraTransform.position, boxCenter);

            Matrix4x4 previousMatrix = Gizmos.matrix;
            Gizmos.matrix = Matrix4x4.TRS(boxCenter, cameraTransform.rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, _detectorBoxSize);
            Gizmos.matrix = previousMatrix;

            //if ()
            //{
            //    Gizmos.color = Color.green;
            //    Gizmos.matrix = Matrix4x4.TRS()
            //    // Draw line from camera to the hit point
            //    Gizmos.DrawLine(cameraTransform.position, cameraTransform.position + cameraTransform.forward * hit.distance);
            //    // Draw cube at the hit point
            //    Gizmos.DrawWireCube(cameraTransform.position + cameraTransform.forward * hit.distance, _detectorBoxSize);
            //}
            //else
            //{
            //    // Draw the gizmos for the box cast at the default parameters
            //    // Draw line from camera to the hit point
            //    Gizmos.DrawLine(cameraTransform.position, cameraTransform.position + cameraTransform.forward * _detectorDistance);
            //    // Draw cube at the hit point
            //    Gizmos.DrawWireCube(cameraTransform.position + cameraTransform.forward * _detectorDistance, _detectorBoxSize);
            //}
        }
    }
}
