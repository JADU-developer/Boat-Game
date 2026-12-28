using UnityEngine;

public interface IInteractable 
{
    public string GetInteractionText();
    public void Interact(Transform player);

}
