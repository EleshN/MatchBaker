using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FoodSmeller : MonoBehaviour
{
    [SerializeField]
    UnityEvent<ScriptableFood> ToInvoke;

    public void InvokeMe(ScriptableFood food)
    {
        ToInvoke?.Invoke(food);
    }

}
