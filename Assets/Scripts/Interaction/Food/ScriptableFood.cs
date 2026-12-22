using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class ScriptableFood : ScriptableObject
{
    public enum FoodType
    {
        NONE,
        BURGER,
        CHOCCOOKIE, GINGCOOKIE, SUGARCOOKIE,
        COCOA, TEA, EGGNOG,
        BLUEPIE, STRAWPIE, PUMPPIE
    }

    public enum FoodLevel
    {
        NONE,
        OVERCOOKED, RAW, COOKED, DECORATED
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
    public Sprite DecoratedImage;
    [SerializeField]
    public string FoodName;

    public Sprite LevelToSprite(ScriptableFood.FoodLevel level)
    {
        switch (level)
        {
            case FoodLevel.RAW:
                return RawImage;
            case FoodLevel.COOKED:
                return CookedImage;
            case FoodLevel.OVERCOOKED:
                return OvercookedImage;
            case FoodLevel.DECORATED:
                return DecoratedImage;
        }
        return CookedImage;
    }
}
