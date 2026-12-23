using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Clickable : MonoBehaviour
{
    bool clickableNow = false;
    [SerializeField]
    Button myButton;
    [SerializeField]
    UnityEvent clickEvent;
    [SerializeField]
    List<GameObject> EnableIfClickable;

    bool trackingMouse = false;
    float _currCooldown = 0; //Exists so clicking to drop item doesnt pick it right back up
    float Cooldown = .5f;

    private bool GetMouseClick()
    {
        return InputManager.instance.ClickInput;
    }

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Clickable Init");
        if (!clickableNow) // condition so that we dont trigger a race and like enable with the trigger before this resolves
        {
            MakeNotClickable();
        }
        if (myButton)
        {
            myButton.onClick.AddListener(clickEvent.Invoke);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (trackingMouse)
        {
            Vector3 mouseScreen = Input.mousePosition;
            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(mouseScreen);
            transform.position = (Vector2)mouseWorld;
            _currCooldown = Cooldown;
            if (GetMouseClick())
            {
                RemoveTracking();
            }
        }
        else if (_currCooldown >= 0)
        {
            _currCooldown -= Time.deltaTime;
        }
    }

    public void MakeClickable()
    {
        if (_currCooldown <= 0)
        {
            Debug.Log("Making clickable");
            clickableNow = true;
            myButton.enabled = true;
            foreach (GameObject g in EnableIfClickable)
            {
                g.SetActive(true);
            }
        }
    }

    public void MakeNotClickable()
    {
        Debug.Log("Making not clickable");
        clickableNow = false;
        if (myButton)
        {
            myButton.enabled = false;
        }
        foreach (GameObject g in EnableIfClickable)
        {
            g.SetActive(false);
        }
    }

    public void AttachToMouse()
    {
        TopDownPlayerMovement.DisableInputs();
        trackingMouse = true;
    }

    public void RemoveTracking()
    {
        _currCooldown = Cooldown;
        TopDownPlayerMovement.EnableInputs();
        trackingMouse = false;
    }
}
