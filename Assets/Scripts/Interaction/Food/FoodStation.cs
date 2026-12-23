using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A station that gives the player food or takes it from them
/// </summary>
public class FoodStation : Clickable
{
    [SerializeField]
    public ScriptableFood GiveFood;
    [SerializeField]
    public ScriptableFood.FoodLevel GiveLevel;

    [SerializeField]
    public ScriptableFood TakeFood;
    [SerializeField]
    public ScriptableFood.FoodLevel TakeLevel;

    #region Clickable Methods
    public bool GivePlayerFood()
    {
        return FoodManager.instance.GivePlayerFood(this);
    }
    public void GivePlayerFoodInv()
    {
        FoodManager.instance.GivePlayerFood(this);
    }

    public bool TakePlayerFood()
    {
        return FoodManager.instance.TakePlayerFood(this);
    }
    public void TakePlayerFoodInv()
    {
        FoodManager.instance.TakePlayerFood(this);
    }
    #endregion
}
