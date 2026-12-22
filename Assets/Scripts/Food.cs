using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Food : MonoBehaviour
{
    enum FoodType
    {
        MoundsBar,
        AlmondJoy
    }

    FoodType type;
    
    // Start is called before the first frame update
    void Start()
    {
        // TODO: randomize
        type = FoodType.MoundsBar;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
