using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TutorialDialogue : DialogueTrigger
{
    [SerializeField] int index = 0;
    private static int GlobalIndex = 0;

    [SerializeField]
    List<GameObject> EnableIfActive;

    [SerializeField]
    List<TutorialDialogue> AllPrompts;


    // Start is called before the first frame update
    void Start()
    {
        if (index == 0)
        {
            CalibrateAll();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GlobalIndex++;
            CalibrateAll();
            GetComponent<Collider2D>().enabled = false;
        }
    }

    void CalibrateAll()
    {
        Debug.Log("Calibrating all tutorial dialogue");
        foreach (TutorialDialogue g in AllPrompts)
        {
            g.Calibrate();
        }
    }

    void Calibrate()
    {
        if (GlobalIndex == index)
        {
            Debug.Log("Calibrating index " + index + " to active");
            foreach (GameObject g in EnableIfActive)
            {
                g.SetActive(true);
            }
            GetComponent<Collider2D>().enabled = false;
            triggerAllDialogue();
        }
        else
        {
            Debug.Log("Calibrating index " + index + " to inactive");
            gameObject.SetActive(GlobalIndex == index - 1);
            foreach (GameObject g in EnableIfActive)
            {
                g.SetActive(false);
            }
        }
    }
}
