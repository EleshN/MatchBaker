using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

public class LineBehavior : MonoBehaviour
{
    [SerializeField]
    List<CustomerBehavior> customerPrefabs = new List<CustomerBehavior>();

    [SerializeField]
    int startingCustomerCount = 3;

    [SerializeField]
    Vector3 offset;

    // need to wait until front of the line actually moves to the front of the
    // line before switching its state to SERVED
    // this is not the right way to do this but im lazy
    [SerializeField]
    readonly float frontLineDelayTime = 4f;

    Queue<CustomerBehavior> line = new Queue<CustomerBehavior>();

    void Start()
    {
        line.Clear();

        Vector3 position = transform.position;
        for (int i = 0; i < startingCustomerCount && customerPrefabs.Count > 0; i++)
        {
            CustomerBehavior prefab = customerPrefabs[Random.Range(0, customerPrefabs.Count)];
            CustomerBehavior customer = Instantiate(prefab, position, Quaternion.identity);
            line.Enqueue(customer);
            customer.EnterLine(position);
            position -= offset;
        }

        if (line.Count > 0)
        {
            line.Peek().Serve();
        }
    }

    public void MoveLineForward()
    {
        if (line.Count == 0)
        {
            return;
        }

        line.Dequeue();

        foreach (CustomerBehavior customer in line)
        {
            customer.AdvanceInLine(offset);
        }

        if (line.Count > 0)
        {
            line.Peek().ServeWithDelay(frontLineDelayTime);
        }
    }
}
