using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Build.Player;
using UnityEngine;


public class LevelData
{
    public int[] scores;
    public bool[] completed;
}


public class SaveData : MonoBehaviour
{
    private static bool dirty = true;

    public static LevelData levelData;
    private static int levelCount = 12;

    

    public static event Action LevelCompleted;


    public static void PutData()
    {

        string levelJson = JsonUtility.ToJson(levelData);
        PlayerPrefs.SetString("levelData", levelJson);

        PlayerPrefs.Save();
        Debug.Log("saved save data");

    }

    public static void GetData()
    {

        try
        {
            string jsonOutput = PlayerPrefs.GetString("levelData");
            if (jsonOutput == "") throw new Exception();
            levelData = JsonUtility.FromJson<LevelData>(jsonOutput);

        }
        catch
        {
            levelData = new LevelData();
            levelData.scores = new int[levelCount];
            levelData.completed = new bool[levelCount];
        }

        Debug.Log("loaded save data");
        dirty = false;

    }

    public void OnEnable()
    {
        if(dirty) GetData();
        //should run before any puts right..?
    }



    public static void CompleteLevel(int level, int score)
    {

        levelData.scores[level] = score;
        levelData.completed[level] = true;
        PutData();
        LevelCompleted?.Invoke();

    }

    public static void ResetLevelCompletion()
    {
        PlayerPrefs.SetString("levelData", "");
        PlayerPrefs.Save();
        GetData();
        LevelCompleted?.Invoke();

    }

    void Update() //delete me pls
    {
        if (Input.GetKeyDown(KeyCode.U))
        {
            CompleteLevel(0, 67);
            CompleteLevel(1, 420);
            Debug.Log("straight ws");
        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            ResetLevelCompletion();
        }
    }

    public static LevelData GetLevelData()
    {
        if (dirty) GetData();

        return levelData;
    }
}
