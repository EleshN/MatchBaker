using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pulse : MonoBehaviour
{
    [SerializeField]
    float minSize;

    [SerializeField]
    float maxSize;

    [SerializeField]
    float pulseSpeed;

    [SerializeField]
    float ShrinkSpeed = 0;

    private bool isShrinking; //if false is growing

    // Update is called once per frame
    void Update()
    {
        if (isShrinking)
        {
            float shrinkSpeed = pulseSpeed;
            if (ShrinkSpeed != 0)
            {
                shrinkSpeed = ShrinkSpeed;
            }
            float newScale = transform.localScale.x - Time.deltaTime * shrinkSpeed;
            transform.localScale = new Vector3(newScale, newScale, 1);
            if (newScale < minSize)
            {
                isShrinking = false;
            }
        }
        else
        {
            float newScale = transform.localScale.x + Time.deltaTime * pulseSpeed;
            transform.localScale = new Vector3(newScale, newScale, 1);
            if (newScale > maxSize)
            {
                isShrinking = true;
            }
        }

    }
}