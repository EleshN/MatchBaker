using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSprite : MonoBehaviour
{
    [SerializeField] private Rigidbody2D targetBody;
    [SerializeField] private float tiltAngle = 2.9f;

    [Tooltip("Horizontal speed needed before the object changes direction.")]
    [SerializeField] private float deadZone = 0.05f;

    [SerializeField]
    FoodManager foodManager;

    private Animator _anim;

    void Start()
    {
        _anim = GetComponent<Animator>();
        Apply(1f, tiltAngle);
    }

    private void LateUpdate()
    {
        if (targetBody == null) return;

        float velocityX = targetBody.velocity.x;

        if (velocityX < -deadZone)
        {
            // Moving left: X scale 1, tilt left (counterclockwise)
            Apply(1, tiltAngle);
        }
        else if (velocityX > deadZone)
        {
            // Moving right: X scale -1, tilt right (clockwise)
            Apply(-1, -tiltAngle);
        }
        // Otherwise keep the last direction

        _anim.SetBool("Walking", targetBody.velocity != Vector2.zero);
        _anim.SetFloat("Foods", (float)foodManager.HowManyFoods());
    }

    private void Apply(float scaleXMult, float angleZ)
    {
        Vector3 scale = transform.localScale;
        scale.x = scaleXMult * Mathf.Abs(scale.x);
        transform.localScale = scale;

        Vector3 rotation = transform.localEulerAngles;
        rotation.z = angleZ;
        transform.localEulerAngles = rotation;
    }
}
