using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LevelProgress
{
    public const string FallbackScene = "LevelSelect";

    static int endingSceneHandle = -1;

    public static bool IsEnding()
    {
        return endingSceneHandle == SceneManager.GetActiveScene().handle;
    }

    public static void CompleteCurrentLevel()
    {
        if (IsEnding())
        {
            return;
        }
        endingSceneHandle = SceneManager.GetActiveScene().handle;

        int level = CurrentLevel();
        LevelData data = SaveData.GetLevelData();
        if (level >= 0 && level < data.completed.Length)
        {
            Score score = Object.FindFirstObjectByType<Score>();
            SaveData.CompleteLevel(level, score ? score.GetScore() : 0);
        }

        string next = level >= 0 ? "Level" + (level + 1) : FallbackScene;
        if (!Application.CanStreamedLevelBeLoaded(next))
        {
            next = FallbackScene;
        }

        if (LevelLoader.instance)
        {
            LevelLoader.instance.LoadScene(next);
        }
        else
        {
            SceneManager.LoadScene(next);
        }
    }

    public static int CurrentLevel()
    {
        Match match = Regex.Match(SceneManager.GetActiveScene().name, @"^Level(\d+)$");
        return match.Success ? int.Parse(match.Groups[1].Value) : -1;
    }
}
