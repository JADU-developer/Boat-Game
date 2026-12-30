using UnityEngine;

public class test : MonoBehaviour, IInteractable
{
    [SerializeField] private OutlineObject outlineObject;


    public string GetInteractionText()
    {
        return "interact";  
    }


    public void Interact(Transform player)
    {
        Debug.Log($"Interact {this.name}");
    }
    public void HoverEnd(Transform player)
    {
        outlineObject.UnOutline();
    }

    public void HoverStart(Transform player)
    {
        outlineObject.Outline();
    }
}
