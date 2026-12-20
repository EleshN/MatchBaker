using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TopDownPlayerMovement : MonoBehaviour
{
    private Vector2 GetMovementInput()
    {
        return InputManager.instance.MoveInput;
    }
    [SerializeField] public float HorizSpeed;
    [SerializeField] public float VertSpeed;
    private static bool AcceptInputs = true;
    public static void DisableInputs()
    {
        AcceptInputs = false;
    }
    public static void EnableInputs()
    {
        AcceptInputs = true;
    }
    public static bool InputsOn()
    {
        return AcceptInputs;
    }
    private Rigidbody2D _rb;

    // Start is called before the first frame update
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (AcceptInputs)
        {
            Vector2 inputs = GetMovementInput();
            _rb.velocity = new Vector2(inputs.x * HorizSpeed, inputs.y * VertSpeed);
        }
    }
}
