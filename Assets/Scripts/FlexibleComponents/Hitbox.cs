using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Hitbox : MonoBehaviour
{
    [SerializeField] List<Health.HealthType> targetHealthTypes;
    [SerializeField] int damage = 1;
    [SerializeField] Vector2 knockbackScaleFactor = new(1, 1);
    [SerializeField] UnityEvent executeOnHit;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<Health>())
        {
            foreach (Health.HealthType ht in targetHealthTypes)
            {
                if (ht == collision.gameObject.GetComponent<Health>().myHealthType)
                {
                    ExecuteHit(collision.gameObject.GetComponent<Health>());
                }
            }
        }
    }

    private void ExecuteHit(Health h)
    {
        h.GetHit(damage, gameObject, knockbackScaleFactor);
        if (executeOnHit != null)
        {
            executeOnHit?.Invoke();
        }
    }
}
