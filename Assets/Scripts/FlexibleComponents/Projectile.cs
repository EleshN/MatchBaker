using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class Projectile : MonoBehaviour
{
    public enum ProjectileType
    {
        LINEAR, LOBBED
    }

    [Header("Arc Launching")]
    public float gravity = -9.81f; // Negative for downward gravity
    private Rigidbody2D _rb;
    [SerializeField] float arcHeight = 1;
    [Header("Linear Launching")]
    [SerializeField] public float shootSpeed;
    [SerializeField] public float spriteAngle;

    // Start is called before the first frame update
    void Start()
    {
        SetUp();
    }

    private void SetUp()
    {
        _rb = GetComponent<Rigidbody2D>();
        gravity = gravity * _rb.gravityScale;
    }

    public void Init(Vector3 target, ProjectileType type)
    {
        if (type == ProjectileType.LOBBED)
        {
            LaunchToTarget(transform.position, target, arcHeight);
        }
        if (type == ProjectileType.LINEAR)
        {
            ShootToTarget(transform.position, target);
        }
    }

    private void LaunchToTarget(Vector2 start, Vector2 end, float h)
    {
        SetUp();

        //Correct Sprite
        // Direction vector
        Vector2 direction = (end - start).normalized;
        // Calculate rotation angle
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        if (Math.Abs(angle - spriteAngle) >= 90)
        {
            GetComponent<SpriteRenderer>().flipX = true;
        }

        float g = Physics2D.gravity.y; // negative
        float displacementX = end.x - start.x;
        float displacementY = end.y - start.y;

        // Apex is above the higher point
        float yApex = Mathf.Max(start.y, end.y) + h;

        // Initial vertical velocity (upwards)
        float vy = Mathf.Sqrt(2 * (yApex - start.y) * -g);

        // Solve quadratic for flight time
        float a = 0.5f * g;
        float b = vy;
        float c = start.y - end.y;

        float discriminant = b * b - 4 * a * c;
        if (discriminant < 0)
        {
            Debug.LogError("No valid trajectory!");
            return;
        }

        float t1 = (-b + Mathf.Sqrt(discriminant)) / (2 * a);
        float t2 = (-b - Mathf.Sqrt(discriminant)) / (2 * a);

        // We want the positive, larger root
        float flightTime = Mathf.Max(t1, t2);
        if (flightTime <= 0)
        {
            Debug.LogError("Invalid flight time!");
            return;
        }

        // Horizontal velocity
        float vx = displacementX / flightTime;

        Vector2 launchVelocity = new Vector2(vx, vy);
        _rb.velocity = launchVelocity;
    }


    /// <summary>
    /// Launches the projectile toward the target.
    /// </summary>
    /// <param name="target">The Transform of the target.</param>
    /// <param name="startPosition">The position from which to launch.</param>
    public void ShootToTarget(Vector2 startPosition, Vector3 target)
    {
        SetUp();

        transform.position = startPosition;

        CustomUtility.RotateToFace(transform, spriteAngle, target);

        // Launch with velocity
        Vector2 direction = (target - transform.position).normalized;
        _rb.velocity = direction * shootSpeed;
    }

    //Function we use for hitting things
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Explode();
        }
    }

    public void Explode()
    {
        Destroy(gameObject);
        //Edit this function if you want to trigger an explosion animation or something
    }
}
