using UnityEngine;

public interface IInteractable
{
    public virtual bool CanInteract()
    {
        return true;
    }
    public string GetInteractionText();
    public void Interact(Transform player);
    public void HoverStart(Transform player);
    public void HoverEnd(Transform player);

}
