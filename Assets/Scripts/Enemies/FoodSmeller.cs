using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FoodSmeller : MonoBehaviour
{
    [SerializeField]
    UnityEvent<Food> ToInvoke;

    public void InvokeMe(Food food)
    {
        ToInvoke?.Invoke(food);
    }

}
