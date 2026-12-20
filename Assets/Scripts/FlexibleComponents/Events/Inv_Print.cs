using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inv_Print : MonoBehaviour
{
    [SerializeField]
    string ToPrint;

    public void InvokePrint()
    {
        Debug.Log(ToPrint);
    }

}
