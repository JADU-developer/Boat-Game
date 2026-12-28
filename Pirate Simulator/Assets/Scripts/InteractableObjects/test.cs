using UnityEngine;

public class test : MonoBehaviour, IInteractable
{
    public string GetInteractionText()
    {
        return "interact";  
    }

    public void Interact(Transform player)
    {
        Debug.Log($"Interact {this.name}");
    }
}
