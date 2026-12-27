using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FoodManager : MonoBehaviour
{
    [SerializeField]
    ScriptableFood NullFood;
    private ScriptableFood leftFood;
    private ScriptableFood rightFood;

    [SerializeField]
    public SpriteRenderer leftSprite;
    [SerializeField]
    public SpriteRenderer rightSprite;

    private ScriptableFood.FoodLevel leftLevel;
    private ScriptableFood.FoodLevel rightLevel;

    public static FoodManager instance;

    public static event System.Action<ScriptableFood, ScriptableFood> FoodTrashed;

    [SerializeField] Sound popSound;
    [SerializeField] Sound trashSound;

    static List<ScriptableFood.FoodType> CookedTypes =
    new List<ScriptableFood.FoodType>{
        ScriptableFood.FoodType.CHOCCOOKIE,
        ScriptableFood.FoodType.GINGCOOKIE,
        ScriptableFood.FoodType.SUGARCOOKIE,
        ScriptableFood.FoodType.BLUEPIE,
        ScriptableFood.FoodType.PUMPPIE,
        ScriptableFood.FoodType.STRAWPIE
    };

    public static bool IsCookedFood(ScriptableFood.FoodType food)
    {
        return CookedTypes.Contains(food);
    }

    static List<ScriptableFood.FoodType> DesirableFoods =
    new List<ScriptableFood.FoodType>{
        ScriptableFood.FoodType.CHOCCOOKIE,
        ScriptableFood.FoodType.GINGCOOKIE,
        ScriptableFood.FoodType.SUGARCOOKIE,
        ScriptableFood.FoodType.BLUEPIE,
        ScriptableFood.FoodType.PUMPPIE,
        ScriptableFood.FoodType.STRAWPIE,
        ScriptableFood.FoodType.COCOA,
        ScriptableFood.FoodType.TEA,
        ScriptableFood.FoodType.EGGNOG,
        ScriptableFood.FoodType.CREAMCOCOA,
        ScriptableFood.FoodType.CREAMTEA,
        ScriptableFood.FoodType.CREAMEGGNOG,
        ScriptableFood.FoodType.MARSHCOCOA,
        ScriptableFood.FoodType.MARSHTEA,
        ScriptableFood.FoodType.MARSHEGGNOG
    };

    public static List<ScriptableFood.FoodType> GetDesirableFoods()
    {
        return DesirableFoods;
    }

    [SerializeField]
    List<ScriptableFood> AllFoods;

    public ScriptableFood TypeToFood(ScriptableFood.FoodType foodType)
    {
        foreach (ScriptableFood s in AllFoods)
        {
            if (s.MyType == foodType)
            {
                return s;
            }
        }
        Debug.Log("Could not find a food of type " + foodType);
        return AllFoods[0];
    }

    public ScriptableFood NameToFood(string name)
    {
        foreach (ScriptableFood s in AllFoods)
        {
            if (s.FoodName == name)
            {
                return s;
            }
            else
            {
            }
        }
        return AllFoods[0];
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
        NullOut();
    }

    public bool GivePlayerFood(FoodStation source)
    {
        AudioManager.instance?.PlaySound(popSound, this.transform);
        Debug.Log("Giving player food");
        if (leftFood.MyType == ScriptableFood.FoodType.NONE)
        {
            Debug.Log("Left hand taking food");
            //Give it to the left one
            leftFood = source.GiveFood;
            leftSprite.sprite = leftFood.LevelToSprite(source.GiveLevel);
            leftLevel = source.GiveLevel;
            return true;
        }
        else if (rightFood.MyType == ScriptableFood.FoodType.NONE)
        {
            Debug.Log("Right hand taking food");
            rightFood = source.GiveFood;
            rightSprite.sprite = rightFood.LevelToSprite(source.GiveLevel);
            rightLevel = source.GiveLevel;
            return true;
        }
        return false;
    }

    public bool TakePlayerFood(FoodStation source)
    {
        return TakePlayerFood(source.TakeFood, source.TakeLevel);
    }

    public bool TakePlayerFood(ScriptableFood food, ScriptableFood.FoodLevel level)
    {
        Debug.Log("Taking player food");
        if (food == NullFood)
        {
            //Null take food is a trash can, discard all food.
            Debug.Log("Trash can!");
            ScriptableFood trashedLeft = leftFood;
            ScriptableFood trashedRight = rightFood;
            NullOut();
            AudioManager.instance?.PlaySound(trashSound, this.transform);
            FoodTrashed?.Invoke(trashedLeft, trashedRight);
            return true;
        }
        else if (leftFood == food && leftLevel == level)
        {
            AudioManager.instance?.PlaySound(popSound, this.transform);
            Debug.Log("Left hand giving food");
            //Give them the left food, right food becomes left food for visual purposes
            if (rightFood != NullFood)
            {
                Debug.Log("Left hand giving food, right food going to left hand");
                leftFood = rightFood;
                leftSprite.sprite = rightSprite.sprite;
                leftLevel = rightLevel;
                rightFood = NullFood;
                rightSprite.sprite = NullFood.CookedImage;
                rightLevel = ScriptableFood.FoodLevel.NONE;
            }
            else
            {
                leftFood = NullFood;
                leftSprite.sprite = NullFood.CookedImage;
                leftLevel = ScriptableFood.FoodLevel.NONE;
            }
            return true;
        }
        else if (rightFood == food && rightLevel == level)
        {
            Debug.Log("right hand givings food");
            rightFood = NullFood;
            rightSprite.sprite = NullFood.CookedImage;
            rightLevel = ScriptableFood.FoodLevel.NONE;
            return true;
        }
        return false;
    }

    public ScriptableFood GetLeftFood()
    {
        return leftFood;
    }

    public ScriptableFood GetRightFood()
    {
        return rightFood;
    }

    public ScriptableFood.FoodLevel GetLeftLevel()
    {
        return leftLevel;
    }

    public ScriptableFood.FoodLevel GetRightLevel()
    {
        return rightLevel;
    }

    private void NullOut()
    {
        leftFood = NullFood;
        rightFood = NullFood;
        leftSprite.sprite = NullFood.CookedImage;
        rightSprite.sprite = NullFood.CookedImage;
        leftLevel = ScriptableFood.FoodLevel.NONE;
        rightLevel = ScriptableFood.FoodLevel.NONE;
    }

    public int HowManyFoods()
    {
        int toReturn = 0;
        if (leftFood != NullFood)
        {
            toReturn++;
        }
        if (rightFood != NullFood)
        {
            toReturn++;
        }
        return toReturn;
    }

    public bool HasFood(ScriptableFood.FoodType whichFood)
    {
        if (leftFood.MyType == whichFood || rightFood.MyType == whichFood)
        {
            if (FoodManager.IsCookedFood(whichFood))
            {
                if (
                    (leftFood.MyType == whichFood && leftLevel == ScriptableFood.FoodLevel.COOKED) ||
                    (rightFood.MyType == whichFood && rightLevel == ScriptableFood.FoodLevel.COOKED)
                )
                {
                    return true;
                }
            }
            else
            {
                return true;
            }
        }
        return false;
    }


}
