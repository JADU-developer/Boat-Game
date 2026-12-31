using UnityEngine;

public abstract class SOItem : ScriptableObject
{
    [Header("General")]
    public string ItemName = "Item Name";
    public string ItemDescription = "Item Description";
    public Sprite ItemIcon;

    [Header("Pick Up")]
    public bool CanPickup = true;
    public Vector3 HoldOffset = Vector3.zero;
    public Vector3 RotationOffset = Vector3.zero;
    public Vector3 ScaleRatio = Vector3.one;

}
