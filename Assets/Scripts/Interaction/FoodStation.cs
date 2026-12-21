using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A station that gives the player food or takes it from them
/// </summary>
public class FoodStation : Clickable
{
    [SerializeField]
    public Food GiveFood;
    [SerializeField]
    public Food.FoodLevel GiveLevel;

    [SerializeField]
    public Food TakeFood;
    [SerializeField]
    public Food.FoodLevel TakeLevel;

    #region Clickable Methods
    public void GivePlayerFood()
    {
        FoodManager.instance.GivePlayerFood(this);
    }

    public void TakePlayerFood()
    {
        FoodManager.instance.TakePlayerFood(this);
    }
    #endregion
}
