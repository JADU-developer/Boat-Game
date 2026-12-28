using UnityEngine;

public class PlayerInteractionSystem : MonoBehaviour
{

    [SerializeField] private Camera playerCam;

    [SerializeField] private float interactionDistance = 3f;
    [SerializeField] private float interactionCheckRadius = 0.2f;
    [SerializeField] private LayerMask interactionLayer;


    private PlayerInputActions _inputActions;
    private IInteractable _currentInteractable;

    private Vector3 _tempLookPos;

    private void Awake()
    {
        _inputActions = new();
        _inputActions.Enable();
    }

    private void OnDestroy()
    {
        _inputActions.Disable();
    }

    private void Update()
    {

        if (Physics.SphereCast(playerCam.transform.position, interactionCheckRadius, playerCam.transform.forward, out RaycastHit hitInfo, interactionDistance, interactionLayer, QueryTriggerInteraction.Ignore))
        {
            _tempLookPos = hitInfo.point;
            if (hitInfo.collider.TryGetComponent(out IInteractable interactable))
            {
                if (_currentInteractable == null)
                {
                    _currentInteractable = interactable;
                }
                else if (_currentInteractable != interactable)
                {
                    _currentInteractable = interactable;
                }
            }
            else
            {
                _currentInteractable = null;
            }
        }
        else
        {
            _currentInteractable = null;
        }


        if (_inputActions.Player.Interact.WasPressedThisFrame())
        {
            _currentInteractable?.Interact(this.transform);
        }

    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(_tempLookPos , interactionCheckRadius);
    }
}