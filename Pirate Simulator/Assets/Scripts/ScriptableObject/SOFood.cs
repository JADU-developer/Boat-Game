using System;
using System.Collections.Generic;
using UnityEngine;

[Flags]
public enum FoodState
{
    None = 0,
    Raw = 1 << 0,
    Cooked = 1 << 1,
    Chopped = 1 << 2,
    Burned = 1 << 3,
}

public enum StationType
{
    Chopping,
    Cooking,
    Baking,
}

[Serializable]
public class CookingRules
{
    public StationType RequiredStation;
    public FoodState InputFoodState;
    public FoodState BlockedFoodState;
    public FoodState OutputFoodState;
    public float CookTime;
}


[CreateAssetMenu(fileName = "New Food" , menuName = "Scriptable Objects/Foods")]
public class SOFood : SOItem
{
    [Header("Food Details")]

    [Header("Models")]
    public GameObject wholeObject;
    public GameObject cutObject;

    [Header("Material")]
    public Material[] Raw;
    public Material[] Cooked;
    public Material[] Burned;

    [Header("Cooking Rules")]
    public List<CookingRules> Rules;


}
