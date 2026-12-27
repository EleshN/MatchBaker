using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inv_Enable : MonoBehaviour
{
    [SerializeField]
    bool SetActive = true;
    [SerializeField]
    GameObject target;

    public void InvokeEnable()
    {
        target.SetActive(SetActive);
    }
}
