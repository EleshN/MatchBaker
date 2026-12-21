using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
public class Timer : MonoBehaviour
{

  // this is buns sorgy
  [SerializeField]
  private float levelTimer = 120f;

  TextMeshProUGUI text;

  void Start()
  {
    text = GetComponent<TextMeshProUGUI>();
    text.SetText(Mathf.RoundToInt(levelTimer).ToString());
  }

  void FixedUpdate()
  {
    levelTimer -= Time.deltaTime;
  }
  void Update()
  {
     text.SetText(Mathf.RoundToInt(levelTimer).ToString());
  }
  // Update is called once per frame

}
