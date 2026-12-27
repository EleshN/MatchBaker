using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LineBehavior : MonoBehaviour
{
    [SerializeField]
    List<CustomerBehavior> customerPrefabs = new List<CustomerBehavior>();

    public enum NPCType
    {
        PARTRIDGE,
        DOVE,
        HEN,
        CALLINGBIRD,
        RING,
        GOOSE,
        SWAN,
        COW,
        LADY,
        LORD,
        PIPER,
        DRUM
    }

    [SerializeField]
    Vector3 offset;

    // need to wait until front of the line actually moves to the front of the
    // line before switching its state to SERVED
    // this is not the right way to do this but im lazy
    [SerializeField]
    readonly float frontLineDelayTime = 4f;

    [SerializeField]
    float emptyLineEndDelay = 0f;

    [Header("Level Construction")]
    [SerializeField]
    List<LineBehavior.NPCType> LineMembers;
    [SerializeField]
    List<LineBehavior.NPCType> BetrothedNPCs;
    [SerializeField, Dropdown(
        "Blueberry Pie!", "Strawberry Pie!", "Pumpkin Pie!",
        "Chocolate Chip Cookies!", "Gingerbread Cookies!", "Sugar Cookies!",
        "Hot Cocoa!", "Tea!", "Eggnog!",
        "Hot Cocoa With Marshmallows!", "Tea With Marshmallows!", "Eggnog With Marshmallows!",
        "Hot Cocoa With Cream!", "Tea With Cream!", "Eggnog With Cream!"
        )]
    List<string> BetrothedFoods;

    public CustomerBehavior CustomerTypeToPrefab(LineBehavior.NPCType type)
    {
        foreach (CustomerBehavior cb in customerPrefabs)
        {
            if (cb.MyType == type)
            {
                return cb;
            }
        }
        Debug.Log("Did not find a a customer with type " + type);
        return customerPrefabs[0];
    }


    Queue<CustomerBehavior> line = new Queue<CustomerBehavior>();

    void Start()
    {
        line.Clear();

        Vector3 position = transform.position;
        for (int i = 0; i < LineMembers.Count; i++)
        {
            CustomerBehavior prefab = CustomerTypeToPrefab(LineMembers[i]);
            CustomerBehavior customer = Instantiate(prefab, position, Quaternion.identity);
            customer.InitializeLineWaiter(BetrothedNPCs[i], BetrothedFoods[i]);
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

        if (line.Count == 0)
        {
            Invoke(nameof(CompleteLevel), emptyLineEndDelay);
            return;
        }

        foreach (CustomerBehavior customer in line)
        {
            customer.AdvanceInLine(offset);
        }

        if (line.Count > 0)
        {
            line.Peek().ServeWithDelay(frontLineDelayTime);
        }
    }

    void CompleteLevel()
    {
        LevelProgress.CompleteCurrentLevel();
    }
}
