using UnityEngine;
using UnityEngine.UI;

//Have to shout out the brackeys influence
public class OptionsMenu : MonoBehaviour
{
    [SerializeField] Button mainMenuButton;

    private void Start()
    {
        if (mainMenuButton)
        {
            mainMenuButton.onClick.AddListener(Close);
        }
    }

    void Close()
    {
        MenuScreen screen = GetComponent<MenuScreen>();
        if (screen)
        {
            screen.CloseMenu();
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
