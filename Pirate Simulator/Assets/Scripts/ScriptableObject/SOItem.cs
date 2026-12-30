
using UnityEngine;

[CreateAssetMenu(fileName = "New Item" , menuName = "Scriptable Objects/Items" , order = 0)]
public class SOItem : ScriptableObject
{
    public string ItemName;
    public string ItemDescription;
    public Sprite ItemSprite;
        
}
