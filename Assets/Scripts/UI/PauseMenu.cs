using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField]
    GameObject PauseMenuObject;

    [SerializeField]
    GameObject BookMenuObject;

    private GameObject _currentScreen;

    #region 
    private bool GetPauseInput()
    {
        return InputManager.instance.MenuBackInput;
    }
    #endregion

    // Update is called once per frame
    void Update()
    {
        if (!GameManager.instance.IsGamePaused() && GetPauseInput())
        {
            Pause(PauseMenuObject);
        }
        else if (
            GameManager.instance.IsGamePaused()
            && GetPauseInput()
            && _currentScreen.activeInHierarchy
            //Don't do this if we're on another screen, original screen must be enabled
            )
        {
            UnPause();
        }
    }

    public void Pause(GameObject Enable)
    {
        if (GameManager.instance.TogglePause())
        {
            //Game successfully paused
            Time.timeScale = 0f;
            Enable.SetActive(true);
            _currentScreen = Enable;
        }
    }

    public void UnPause()
    {
        Time.timeScale = 1f;
        GameManager.instance.TogglePause();
        _currentScreen.gameObject.SetActive(false);
    }

    public void PauseOrUnpause(GameObject enable)
    {
        if (!GameManager.instance.IsGamePaused())
        {
            Pause(enable);
        }
        else
        {
            UnPause();
        }
    }

    public void GoToLevelSelect()
    {
        LeaveTo("LevelSelect");
    }

    public void GoToMainMenu()
    {
        LeaveTo("MainMenu");
    }

    void LeaveTo(string sceneName)
    {
        GameManager.instance.MainMenuReset();
        if (LevelLoader.instance)
        {
            LevelLoader.instance.LoadScene(sceneName);
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        }
    }
}
