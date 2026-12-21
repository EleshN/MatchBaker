using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FoodSmeller : MonoBehaviour
{
    [SerializeField]
    UnityEvent ToInvoke;

    public void InvokeMe()
    {
        ToInvoke?.Invoke();
    }

}
