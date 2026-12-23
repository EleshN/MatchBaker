using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodSwapper : Clickable
{
    [SerializeField]
    bool CanHoldFood;
    [SerializeField]
    FoodStation SoloGiver;

    [SerializeField]
    List<FoodStation> Swappers;

    public void ClickMe()
    {
        bool gaveFood = false;
        foreach (FoodStation fs in Swappers)
        {
            if (fs.TakePlayerFood())
            {
                gaveFood = true;
                fs.GivePlayerFood();
                break;
            }
        }

        if (!gaveFood && CanHoldFood && SoloGiver)
        {
            SoloGiver.GivePlayerFood();
        }
    }
}
