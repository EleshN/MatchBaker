using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class ScriptableFood : ScriptableObject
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

    public static FoodType RandomFoodType()
    {
        List<FoodType> types = new List<FoodType>((FoodType[])System.Enum.GetValues(typeof(FoodType)));
        types.Remove(FoodType.NONE);
        return types[Random.Range(0, types.Count)];
    }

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
        }
        return CookedImage;
    }
}
