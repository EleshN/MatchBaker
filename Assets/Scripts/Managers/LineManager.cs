using System.Collections.Generic;
using UnityEngine;

public class LineManager : MonoBehaviour
{
    [SerializeField]
    Vector3 anchorPosition;

    [SerializeField]
    Vector3 offset;

    Queue<Customer> line = new Queue<Customer>();

    public void Initialize(List<Customer> customers)
    {
        line.Clear();

        Vector3 position = anchorPosition;
        foreach (Customer customer in customers)
        {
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
