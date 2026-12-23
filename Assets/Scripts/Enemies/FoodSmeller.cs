using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FoodSmeller : MonoBehaviour
{
    [SerializeField]
    UnityEvent<ScriptableFood, ScriptableFood.FoodLevel, ScriptableFood, ScriptableFood.FoodLevel> ToInvoke;

    public void InvokeMe(ScriptableFood leftFood, ScriptableFood.FoodLevel leftLevel, ScriptableFood rightFood, ScriptableFood.FoodLevel rightLevel)
    {
        ToInvoke?.Invoke(leftFood, leftLevel, rightFood, rightLevel);
    }

}
