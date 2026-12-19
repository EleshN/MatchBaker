using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance = null;

    [SerializeField]
    private LineManager lineManager;

    private bool _paused = false;

    private bool _canPause = true;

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

        DontDestroyOnLoad(gameObject);
    }

    public bool TogglePause()
    {
        if (_paused)
        {
            //Unpause from paused
            _paused = false;
            return true;
        }
        else if (_canPause)
        {
            //Pause from unpaused
            _paused = true;
            return true;
        }
        else
        {
            //Not paused and cannot pause
            return false;
        }
    }

    public bool IsGamePaused()
    {
        return _paused;
    }

    public void SetCanPause(bool toSet)
    {
        _canPause = toSet;
    }

    public void MainMenuReset()
    {
        _canPause = true;
        _paused = false;
        Time.timeScale = 1;
        //This is called from pause menu so have to reset timescale
        //Reset any sort of game / play specific variables here
    }
}
