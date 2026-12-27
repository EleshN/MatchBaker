using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Inv_OnEnable : MonoBehaviour
{
    [SerializeField] UnityEvent ToInvoke;

    void OnEnable()
    {
        ToInvoke?.Invoke();
    }
}
