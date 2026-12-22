using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatchBehavior : MonoBehaviour
{
    LineBehavior line;

    void Awake()
    {
        line = FindFirstObjectByType<LineBehavior>();
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other) {
        CustomerBehavior otherCustomer = other.gameObject.GetComponent<CustomerBehavior>();
        if (otherCustomer && otherCustomer.IsServed())
        {
            CustomerBehavior customer = gameObject.GetComponent<CustomerBehavior>();
            customer.Match();
            otherCustomer.Match();

            if (line)
            {
                line.MoveLineForward();
            }
        }

        
    }
}