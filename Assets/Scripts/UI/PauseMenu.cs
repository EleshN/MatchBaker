using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField]
    MenuScreen PauseMenuObject;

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
            Pause();
        }
        else if (
            GameManager.instance.IsGamePaused()
            && GetPauseInput()
            && PauseMenuObject.gameObject.activeInHierarchy
            //Don't do this if we're on another screen, original screen must be enabled
            )
        {
            UnPause();
        }
    }

    public void Pause()
    {
        if (GameManager.instance.TogglePause())
        {
            //Game successfully paused
            Time.timeScale = 0f;
            PauseMenuObject.gameObject.SetActive(true);
        }
    }

    public void UnPause()
    {
        Time.timeScale = 1f;
        GameManager.instance.TogglePause();
        PauseMenuObject.GetComponent<MenuScreen>().DisableOtherScreens(); //Safeguard against unpausing while not on main pause menu
        PauseMenuObject.gameObject.SetActive(false);
    }

    public void PauseOrUnpause()
    {
        if (!GameManager.instance.IsGamePaused())
        {
            Pause();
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
