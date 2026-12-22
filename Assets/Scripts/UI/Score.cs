using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
public class Score : MonoBehaviour
{

    // this is buns sorgy
    int score;
    TextMeshProUGUI text;

    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    public void AddScore(int points)
    {
        score += points;
        text.SetText(score.ToString());
    }

    public int GetScore()
    {
        return score;
    }
}
