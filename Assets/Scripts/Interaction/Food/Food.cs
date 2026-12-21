using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class Food : ScriptableObject
{
    public enum FoodType
    {
        NONE,
        BURGER, COCOA, PIE
    }

    public enum FoodLevel
    {
        NONE,
        OVERCOOKED, RAW, COOKED
    }
    [SerializeField]
    public FoodType MyType;

    [SerializeField]
    public Sprite RawImage;
    [SerializeField]
    public Sprite CookedImage;
    [SerializeField]
    public Sprite OvercookedImage;
    [SerializeField]
    public string FoodName;

    public Sprite LevelToSprite(Food.FoodLevel level)
    {
        switch (level)
        {
            case FoodLevel.RAW:
                return RawImage;
            case FoodLevel.COOKED:
                return CookedImage;
            case FoodLevel.OVERCOOKED:
                return OvercookedImage;
        }
        return CookedImage;
    }
}
