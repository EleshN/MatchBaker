using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RoofSprite : MonoBehaviour
{
    [SerializeField] Image roofImg;
    [SerializeField] float targetAlpha;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            roofImg.color = new Color(
                roofImg.color.r,
                roofImg.color.g,
                roofImg.color.b,
                targetAlpha
            );
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.name != "FoodZone")
        {
            roofImg.color = new Color(
                roofImg.color.r,
                roofImg.color.g,
                roofImg.color.b,
                1
            );
        }
    }
}
