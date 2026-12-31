using UnityEngine;

public class PlayerPickUpSystem : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private Camera playerCam;
    [SerializeField] private PlayerInteractionSystem playerInteractionSystem;
    [SerializeField] private LayerMask PickUpLayer;
    [SerializeField] private Transform HoldPoint;

    private WorldItem _currentPickedItem = null;
    private WorldItem _currentWorldItem = null;
    private PlayerInputActions _inputActions;

    void Awake()
    {
        _inputActions = new();
        _inputActions.Enable();
    }

    void OnDisable()
    {
        _inputActions.Disable();
    }

    void Update()
    {
        RaycastHit hitInfo = playerInteractionSystem.GetHitInfo();
        if (hitInfo.collider != null)
        {
            if (hitInfo.collider.TryGetComponent(out WorldItem worldItem))
            {
                _currentWorldItem = worldItem;
            }
        }


        if (_currentWorldItem == null) return;

        if (_inputActions.Player.PickUp.WasPressedThisFrame())
        {
            PickUp(_currentWorldItem);
        }

        if (_inputActions.Player.Drop.WasPressedThisFrame())
        {
            Drop();
        }
    }

    private void PickUp(WorldItem item)
    {
        if (_currentPickedItem != null)
        {
            return;
        }

        _currentPickedItem = item;
        _currentPickedItem.DisablePhysic();
        _currentPickedItem.transform.SetParent(HoldPoint);
        _currentPickedItem.transform.position = HoldPoint.position;
    }

    private void Drop()
    {
        if (_currentPickedItem == null)
        {
            return;
        }

        _currentPickedItem.EnablePhysic();
        _currentPickedItem.transform.SetParent(null);
        // _currentPickedItem.transform.position = HoldPoint.position;
        _currentPickedItem = null;
    }


}
