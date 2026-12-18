using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Holds static functions that are useful in the rest of the project
/// </summary>
public class CustomUtility
{
    public static int ScaleToDir(Transform t)
    {
        if (t.localScale.x < 0)
        {
            return -1;
        }
        return 1;
    }

    /// <summary>
    /// Draws a gizmo/line representation of a Physics2D.BoxCast.
    /// </summary>
    public static void DrawBoxCast(Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, Color color)
    {
        // Normalize direction in case it isn't
        direction.Normalize();

        // Half-size for easier math
        Vector2 halfSize = size * 0.5f;

        // Create the local corner positions before rotation
        Vector2[] localCorners = new Vector2[4];
        localCorners[0] = new Vector2(-halfSize.x, -halfSize.y); // Bottom-left
        localCorners[1] = new Vector2(halfSize.x, -halfSize.y);  // Bottom-right
        localCorners[2] = new Vector2(halfSize.x, halfSize.y);   // Top-right
        localCorners[3] = new Vector2(-halfSize.x, halfSize.y);  // Top-left

        // Rotation quaternion
        Quaternion rot = Quaternion.Euler(0, 0, angle);

        // World-space corners at start
        Vector2[] startCorners = new Vector2[4];
        for (int i = 0; i < 4; i++)
            startCorners[i] = origin + (Vector2)(rot * localCorners[i]);

        // World-space corners at end
        Vector2 castOffset = direction * distance;
        Vector2[] endCorners = new Vector2[4];
        for (int i = 0; i < 4; i++)
            endCorners[i] = startCorners[i] + castOffset;

        // Draw start box
        DrawPolygon(startCorners, color);

        // Draw end box
        DrawPolygon(endCorners, color * 0.5f);

        // Connect start and end corners
        for (int i = 0; i < 4; i++)
            Debug.DrawLine(startCorners[i], endCorners[i], color);
    }

    public static void DrawPolygon(Vector2[] points, Color color)
    {
        for (int i = 0; i < points.Length; i++)
            Debug.DrawLine(points[i], points[(i + 1) % points.Length], color);
    }

    public static void DrawCircle(Vector3 center, float radius, Color color, int segments = 32, float duration = 0f)
    {
        float angleStep = 360f / segments;
        Vector3 prevPoint = center + new Vector3(Mathf.Cos(0f), Mathf.Sin(0f), 0f) * radius;

        for (int i = 1; i <= segments; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector3 newPoint = center + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius;

            Debug.DrawLine(prevPoint, newPoint, color, duration);
            prevPoint = newPoint;
        }
    }

    public static Vector2[] GetWorldPoints(PolygonCollider2D poly)
    {
        Vector2[] worldPoints = new Vector2[poly.points.Length];
        for (int i = 0; i < poly.points.Length; i++)
        {
            worldPoints[i] = poly.transform.TransformPoint(poly.points[i]);
        }
        return worldPoints;
    }

    public static void RotateToFace(Transform origin, float spriteStartingAngle, Vector3 target)
    {
        // Direction vector
        Vector2 direction = (target - origin.position).normalized;

        // Calculate rotation angle
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        //Correct Sprite
        if (Math.Abs(angle - spriteStartingAngle) >= 90)
        {
            origin.GetComponent<SpriteRenderer>().flipY = true;
        }

        // Apply starting angle offset (because the sprite might not be aligned with +X)
        origin.rotation = Quaternion.Euler(0f, 0f, angle - spriteStartingAngle);
    }

    public static void FlipToFaceX(Transform origin, Vector3 target, bool facesRight)
    {
        //Case 1: no flip required
        if ((target.x > origin.position.x && facesRight)
        || (target.x < origin.position.x && !facesRight))
        {
            origin.localScale = new Vector3(Math.Abs(origin.localScale.x), origin.localScale.y, origin.localScale.z);
        }
        else
        {
            //Case 2: flipping necessary
            origin.localScale = new Vector3(-1 * Math.Abs(origin.localScale.x), origin.localScale.y, origin.localScale.z);
        }
    }
}
