using System;
using Unity.VisualScripting;
using UnityEngine;


public class SaveData : MonoBehaviour
{

    public static int highestCompleted;
    private static bool dirty = true;
    public static int levelCount = 10;

    public static event Action LevelCompleted;

    public static void PutData()
    {
        PlayerPrefs.SetInt("highestCompleted", highestCompleted);
        PlayerPrefs.Save();
        Debug.Log("saved save data");

    }

    public static void GetData()
    {

        highestCompleted = PlayerPrefs.GetInt("highestCompleted");
        Debug.Log("loaded save data");
        dirty = false;

    }


    public static void CompleteLevel()
    {

        GetData();
        highestCompleted++;
        // save before notifying: listeners call IsLevelCompleted, which reloads from PlayerPrefs
        PutData();
        LevelCompleted?.Invoke();

    }

    public static void ResetLevelCompletion()
    {

        highestCompleted = 0;
        PutData();
        LevelCompleted?.Invoke();

    }

    public static bool IsLevelCompleted(int level) {
        if (dirty) GetData();
        
        return highestCompleted >= level;
    }
}
