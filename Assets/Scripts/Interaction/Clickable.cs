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

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Clickable Init");
        if (!clickableNow) // condition so that we dont trigger a race and like enable with the trigger before this resolves
        {
            MakeNotClickable();
        }
        myButton.onClick.AddListener(clickEvent.Invoke);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void MakeClickable()
    {
        Debug.Log("Making clickable");
        clickableNow = true;
        myButton.enabled = true;
        foreach (GameObject g in EnableIfClickable)
        {
            g.SetActive(true);
        }
    }

    public void MakeNotClickable()
    {
        Debug.Log("Making not clickable");
        clickableNow = false;
        myButton.enabled = false;
        foreach (GameObject g in EnableIfClickable)
        {
            g.SetActive(false);
        }
    }
}
