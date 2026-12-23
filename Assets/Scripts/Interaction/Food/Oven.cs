using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Warmed in owen
/// </summary>
public class Oven : Clickable
{
    public enum OvenState
    {
        EMPTY, COOKING
    }
    private OvenState _currentState = OvenState.EMPTY;
    private float _currCookTime = 0;
    /// <summary>
    /// The min amount of time before something becomes cooked
    /// </summary>
    [SerializeField] float MinCookTime;
    /// <summary>
    /// Over this time, you are about to burn and should get a warning
    /// </summary>
    [SerializeField] float WarningTime;
    /// <summary>
    /// If you cook for longer than this, the food will burn
    /// </summary>
    [SerializeField] float MaxCookTime;
    [SerializeField] Slider timeTracker;
    [SerializeField] FoodStation Giver;
    [SerializeField] List<FoodStation> Takers;
    [SerializeField] Color orange;
    [SerializeField] Sprite EmptySprite;
    [SerializeField] Sprite CookingSprite;
    [SerializeField] Sprite BurningSprite;
    [SerializeField] Image myImg;
    [SerializeField] Sound fireSound;
    [SerializeField] Sound dingSound;
    [SerializeField] Sound tickSound;
    private AudioSource ovenSound;

    [SerializeField] bool SeparateTakeGive = true;

    [SerializeField]
    public GameObject BurnObject;

    float _ovenCurrCooldown = 0;
    float MaxCooldown = .25f;

    void Awake()
    {
        timeTracker.minValue = 0;
        timeTracker.maxValue = MinCookTime;
        timeTracker.gameObject.SetActive(false);
        if (BurnObject)
        {
            BurnObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (_ovenCurrCooldown > 0) // Only click once every quarter second to avoid double clicks
        {
            _ovenCurrCooldown -= Time.deltaTime;
        }

        if (_currentState == OvenState.COOKING)
        {

            _currCookTime += Time.deltaTime;
            timeTracker.value = Math.Min(_currCookTime, MinCookTime);

            if (timeTracker.fillRect.GetComponent<Image>().color == Color.yellow)
            {
                if (_currCookTime > MinCookTime)
                {
                    timeTracker.fillRect.GetComponent<Image>().color = Color.green;
                    Giver.GiveLevel = ScriptableFood.FoodLevel.COOKED;

                    if (ovenSound != null) Destroy(ovenSound.gameObject);
                    if (dingSound.clip != null)
                    {
                        AudioManager.instance?.PlaySound(dingSound, this.transform);
                    }
                }
            }
            else if (timeTracker.fillRect.GetComponent<Image>().color == Color.green)
            {
                if (_currCookTime > WarningTime)
                {
                    timeTracker.fillRect.GetComponent<Image>().color = orange;
                }
            }
            else if (timeTracker.fillRect.GetComponent<Image>().color == orange)
            {
                if (_currCookTime > MaxCookTime)
                {
                    if (BurnObject)
                    {
                        BurnObject.SetActive(true);
                    }
                    myImg.sprite = BurningSprite;
                    timeTracker.fillRect.GetComponent<Image>().color = Color.red;
                    Giver.GiveLevel = ScriptableFood.FoodLevel.OVERCOOKED;
                    if (ovenSound != null) Destroy(ovenSound.gameObject);
                    if (fireSound.clip != null)
                    {
                        ovenSound = AudioManager.instance?.PlaySound(fireSound, this.transform);
                    }
                }
            }
        }
        else
        {
            if (ovenSound != null) Destroy(ovenSound.gameObject);
        }
    }

    public void ClickMe()
    {
        Debug.Log("Clicked oven!");
        if (_ovenCurrCooldown <= 0)
        {
            _ovenCurrCooldown = MaxCooldown;
            if (_currentState == OvenState.COOKING)
            {
                if (Giver.GivePlayerFood())
                {
                    if (BurnObject)
                    {
                        BurnObject.SetActive(false);
                    }
                    _currentState = OvenState.EMPTY;
                    myImg.sprite = EmptySprite;
                    timeTracker.gameObject.SetActive(false);
                }
                else
                {
                    Debug.Log("Failed to give");
                }
            }
            else if (_currentState == OvenState.EMPTY)
            {
                //Deposit food in
                OvenState _nextState = _currentState;
                foreach (FoodStation fs in Takers)
                {
                    if (fs.TakePlayerFood())
                    {
                        _nextState = OvenState.COOKING;
                        _currCookTime = 0;
                        myImg.sprite = CookingSprite;
                        if (SeparateTakeGive)
                        {
                            Giver.GiveLevel = ScriptableFood.FoodLevel.RAW;
                            Giver.GiveFood = fs.TakeFood;
                        }
                        timeTracker.gameObject.SetActive(true);
                        timeTracker.value = 0;
                        timeTracker.fillRect.GetComponent<Image>().color = Color.yellow;
                        break;
                    }
                }
                _currentState = _nextState;
                if (_nextState == OvenState.COOKING)
                {
                    if (tickSound.clip != null)
                    {
                        ovenSound = AudioManager.instance?.PlaySound(tickSound, this.transform);
                    }
                }

            }
        }
        else
        {
            Debug.Log("Skipped oven click, cooldown was " + _ovenCurrCooldown);
        }
    }
}
