using System.Collections.Generic;
using UnityEngine;

public class LineBehavior : MonoBehaviour
{
    [SerializeField]
    Customer customerPrefab;

    [SerializeField]
    int startingCustomerCount = 3;

    [SerializeField]
    Vector3 offset;

    Queue<Customer> line = new Queue<Customer>();

    void Start()
    {
        line.Clear();

        Vector3 position = transform.position;
        for (int i = 0; i < startingCustomerCount; i++)
        {
            Customer customer = Instantiate(customerPrefab, position, Quaternion.identity);
            line.Enqueue(customer);
            customer.EnterLine(position);
            position -= offset;
        }
    }

    public void MoveLineForward()
    {
        if (line.Count == 0)
        {
            return;
        }

        Customer front = line.Dequeue();
        front.Serve();

        foreach (Customer customer in line)
        {
            customer.AdvanceInLine(offset);
        }
    }
}
