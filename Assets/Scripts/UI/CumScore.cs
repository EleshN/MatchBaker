using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using System.Linq;


public class CumScore : MonoBehaviour
{
    TextMeshProUGUI text;

    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        SaveData.LevelCompleted += UpdateScore;
        UpdateScore();
        
    }

    void UpdateScore()
    {
        LevelData ld = SaveData.GetLevelData();
        text.SetText(ld.scores.Sum().ToString());
        
    }

    // Update is called once per frame

}
