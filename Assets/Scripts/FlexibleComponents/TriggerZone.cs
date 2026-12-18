using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class TriggerZone : MonoBehaviour
{
    [SerializeField] LayerMask whatIsDetectable;
    [SerializeField] Collider2D referenceCollider;
    [SerializeField] float cooldown;
    [SerializeField] UnityEvent executeOnDetect;
    [SerializeField] GameObjectEvent executeOnDetectWithArgument;
    private float _currentCooldown;

    // Update is called once per frame
    void Update()
    {
        if (_currentCooldown > 0)
        {
            _currentCooldown -= Time.deltaTime;
        }
        else
        {
            GameObject[] obj = CastCollider(referenceCollider, whatIsDetectable);
            if (obj.Length > 0)
            {
                _currentCooldown = cooldown;
                executeOnDetect?.Invoke();
                if (executeOnDetectWithArgument != null)
                {
                    foreach (GameObject g in obj)
                    {
                        executeOnDetectWithArgument?.Invoke(g);
                    }
                }
            }
        }
    }

    public static GameObject[] CastCollider(Collider2D col, LayerMask layerMask)
    {
        if (col == null)
        {
            Debug.LogError("Collider2D is null.");
            return new GameObject[0];
        }

        RaycastHit2D[] hits = null;

        // Circle
        if (col is CircleCollider2D circle)
        {
            float scaledRadius = circle.radius * Math.Abs(col.transform.lossyScale.x); //A bit jank, relying only on X scale
            Vector2 origin = (Vector2)circle.transform.position + circle.offset;
            hits = Physics2D.CircleCastAll(origin, scaledRadius, Vector2.zero, 0f, layerMask);
            CustomUtility.DrawCircle(origin, scaledRadius, Color.magenta);
        }
        // Box
        else if (col is BoxCollider2D box)
        {
            Vector2 origin = (Vector2)box.transform.position + box.offset;
            Vector2 newSize = new Vector2(
                box.size.x * Math.Abs(col.transform.lossyScale.x),
                box.size.y * Math.Abs(col.transform.lossyScale.y)
            );
            hits = Physics2D.BoxCastAll(origin, newSize, box.transform.eulerAngles.z, Vector2.zero, 0f, layerMask);
            CustomUtility.DrawBoxCast(origin, newSize, box.transform.eulerAngles.z, Vector2.zero, 0f, Color.magenta);
        }
        // Polygon → approximate with bounds
        //The collider actually has to be enabled to work like this unfortunately, and I couldn't find a good workaround.
        else if (col is PolygonCollider2D poly)
        {
            // Prepare results buffer
            List<Collider2D> results = new List<Collider2D>();

            // Define a contact filter with your layer mask
            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(layerMask);
            filter.useTriggers = true; // optional: include triggers?

            // Perform overlap check directly against the polygon collider
            poly.Overlap(filter, results);

            // Convert to GameObjects
            List<GameObject> objs = new List<GameObject>();
            foreach (Collider2D c in results)
            {
                objs.Add(c.gameObject);
            }

            // 4. Debug draw the polygon outline
            Vector2[] worldPoints = CustomUtility.GetWorldPoints(poly);
            CustomUtility.DrawPolygon(CustomUtility.GetWorldPoints(poly), Color.magenta);
            return objs.ToArray();
        }
        else
        {
            Debug.LogError($"Collider type {col.GetType().Name} not supported for casting.");
            return new GameObject[0];
        }

        // Convert hits to GameObjects
        GameObject[] hitObjects = new GameObject[hits.Length];
        for (int i = 0; i < hits.Length; i++)
            hitObjects[i] = hits[i].collider.gameObject;

        return hitObjects;
    }

    public void SampleCallWithArgument(GameObject g)
    {
        print("We casted on " + g.name);
    }

}
