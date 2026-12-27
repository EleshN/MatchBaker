using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Lifetime : MonoBehaviour
{
    // Kills an object after a certain amount of time
    [SerializeField]
    int time;

    private float timeRemaining;

    private void Awake()
    {
        timeRemaining = time;
    }

    [SerializeField] bool destroyOnFinish = true;
    [SerializeField] UnityEvent executeOnFinish;

    // Update is called once per frame
    void Update()
    {
        if (timeRemaining <= 0)
        {
            executeOnFinish?.Invoke();

            if (destroyOnFinish)
            {
                Destroy(this.gameObject);
            }
            else
            {
                Destroy(this);
            }
        }
        else
        {
            timeRemaining -= Time.deltaTime;
        }
    }
}
