using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

public class MenuScreen : MonoBehaviour
{
    //Typically the menu that created this screen
    //For example, if this is on an options menu, a pause menu would have created it.
    private GameObject _enableOnClose;

    //Not required, only necessary for menus that open other menus
    //Such as a central pause menu
    [SerializeField]
    public List<GameObject> menusToOpen;

    #region 
    private bool GetBackInput()
    {
        return InputManager.instance.MenuBackInput;
    }
    #endregion

    public void init(GameObject parent)
    {
        _enableOnClose = parent;
        OpenMenu();
    }

    private void OpenMenu()
    {
        gameObject.SetActive(true);
        _enableOnClose.SetActive(false);
    }

    //Function for a button to call that closes out this menu
    public void CloseMenu()
    {
        _enableOnClose.SetActive(true);
        gameObject.SetActive(false);
    }

    //Function for a button to call that opens another menu screen
    public void OpenOtherScreen(int whichMenuToOpen)
    {
        if (whichMenuToOpen >= menusToOpen.Count)
        {
            throw new Exception(gameObject.name + " received a call to OpenOtherScreen with an argument of "
                + whichMenuToOpen
                + ", but it only has "
                + menusToOpen.Count
                + " registered menus. You probably need to assign more registered menus in the inspector, or you're using the wrong index.");
        }
        GameObject MenuToOpen = menusToOpen[whichMenuToOpen];
        if (MenuToOpen)
        {
            if (MenuToOpen.GetComponent<MenuScreen>())
            {
                MenuToOpen.GetComponent<MenuScreen>().init(gameObject);
            }
            else
            {
                throw new Exception(gameObject.name + " tried to call OpenOtherScreen on object " +
                    MenuToOpen.name +
                    " but it did not have a MenuScreen component. You probably need to attach a MenuScreen component to "
                    + MenuToOpen.name + ".");
            }
        }
        else
        {
            throw new Exception(gameObject.name + " tried to call OpenOtherScreen but no other screen was assigned.");
        }

    }

    void Update()
    {
        if (GetBackInput() && gameObject.activeInHierarchy)
        {
            if (_enableOnClose)
            {
                CloseMenu();
            }
        }
    }

    public void DisableOtherScreens()
    {
        foreach (GameObject g in menusToOpen)
        {
            g.SetActive(false);
        }
    }
}
