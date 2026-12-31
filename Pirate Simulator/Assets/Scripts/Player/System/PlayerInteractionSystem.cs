using System;
using System.Reflection.Metadata.Ecma335;
using UnityEngine;

public class PlayerInteractionSystem : MonoBehaviour
{

    [SerializeField] private Camera playerCam;

    [SerializeField] private float interactionDistance = 3f;
    [SerializeField] private float interactionCheckRadius = 0.2f;
    [SerializeField] private LayerMask interactionLayer;

    private RaycastHit hitInfo;

    private PlayerInputActions _inputActions;
    private IInteractable _currentInteractable;

    public Action<IInteractable> OnInteractableObjectChange;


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
        SearchInteractableObjects();

        if (_inputActions.Player.Interact.WasPressedThisFrame())
        {
            if (_currentInteractable.CanInteract())
            {
                _currentInteractable?.Interact(this.transform);
            }
        }
    }

    private void SearchInteractableObjects()
    {
        if (Physics.SphereCast(playerCam.transform.position, interactionCheckRadius, playerCam.transform.forward, out hitInfo, interactionDistance, interactionLayer, QueryTriggerInteraction.Ignore))
        {
            if (hitInfo.collider.TryGetComponent(out IInteractable interactable))
            {
                if (_currentInteractable == null)
                {
                    _currentInteractable = interactable;
                    _currentInteractable.HoverStart(this.transform);
                }
                else if (_currentInteractable != interactable)
                {
                    _currentInteractable.HoverEnd(this.transform);
                    _currentInteractable = interactable;
                    _currentInteractable.HoverStart(this.transform);
                }
            }
            else
            {
                _currentInteractable?.HoverEnd(this.transform);
                _currentInteractable = null;
            }
        }
        else
        {
            _currentInteractable?.HoverEnd(this.transform);
            _currentInteractable = null;
        }
    }

    public RaycastHit GetHitInfo() => hitInfo;

}