using System;
using UnityEngine;

[Flags]
public enum FoodState
{
    None = 0,
    Raw = 1 << 0,
    Cooked = 1 << 1,
    Chopped = 1 << 2,
    Baked = 1 << 3,

}

[CreateAssetMenu(fileName = "New Food" , menuName = "Scriptable Objects/Foods")]
public class SOFood : SOItem
{
    public FoodState CurrentState;

}
