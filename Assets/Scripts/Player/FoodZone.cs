using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FoodZone : MonoBehaviour
{
    private bool _expanding = false;
    private Collider2D myCollider;
    private SpriteRenderer mySprite;
    private Vector2 StartingScale;
    [SerializeField]
    public float ExpandSpeed;
    [SerializeField]
    public Vector2 maxScale;

    private bool GetRightClickHeld()
    {
        return InputManager.instance.RightClickHeld && TopDownPlayerMovement.InputsOn();
    }
    // Start is called before the first frame update
    void Start()
    {
        StartingScale = transform.localScale;
        myCollider = GetComponent<Collider2D>();
        mySprite = GetComponent<SpriteRenderer>();
        myCollider.enabled = false;
        mySprite.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!_expanding && GetRightClickHeld())
        {
            _expanding = true;
            transform.localScale = StartingScale;
            myCollider.enabled = true;
            mySprite.enabled = true;

        }
        else if (_expanding)
        {
            if (transform.localScale.x < maxScale.x)
            {
                transform.localScale = new Vector3(
                    transform.localScale.x + ExpandSpeed * Time.deltaTime,
                    transform.localScale.y + ExpandSpeed * 2 * Time.deltaTime,
                    transform.localScale.z
                );
            }
            if (!GetRightClickHeld())
            {
                _expanding = false;
                myCollider.enabled = false;
                mySprite.enabled = false;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        CustomerBehavior customer = collision.GetComponentInParent<CustomerBehavior>();
        if (customer)
        {
            FoodManager foodManager = FoodManager.instance;
            customer.OnSmellFood(
                foodManager.GetLeftFood(), foodManager.GetLeftLevel(),
                foodManager.GetRightFood(), foodManager.GetRightLevel());
        }
    }
}
