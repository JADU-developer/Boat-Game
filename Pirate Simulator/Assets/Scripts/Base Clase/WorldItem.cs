using UnityEngine;

public class WorldItem : MonoBehaviour
{
    [SerializeField] private SOItem item;

    private Rigidbody rb;
    private Collider[] cols;
    private LayerMask itemLayer;

    public bool CanPickup()
    {
        return item.CanPickup;
    }

    public void EnablePhysic()
    {
        if (rb == null) GetReferences();

        rb.isKinematic = false;
        foreach (Collider collider in cols)
        {
            collider.enabled = true;
        }
    }

    public void DisablePhysic()
    {
        if (rb == null)
        {
            GetReferences();
        }
        rb.isKinematic = true;
        foreach (Collider collider in cols)
        {
            collider.enabled = false;
        }
    }

    public LayerMask GetItemLayer()
    {
        return itemLayer;
    }

    public SOItem GetItemSO() => item;

    private void GetReferences()
    {
        rb = GetComponentInChildren<Rigidbody>();
        cols = GetComponentsInChildren<Collider>(true);
        itemLayer = gameObject.layer;
    }
}
