using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Executes an event every x seconds
/// X can be any value in between the two intervals
/// if they have the same value it will always be that value.
/// </summary>
public class Clock : MonoBehaviour
{
    [SerializeField] UnityEvent executeOnTick;
    /// <summary>
    /// The minimum and maximum cooldown for this clock
    /// </summary>
    [SerializeField] Vector2 interval;
    [SerializeField] float initialDelay;
    private float _currentTimer;

    // Start is called before the first frame update
    void Start()
    {
        _currentTimer = initialDelay + Random.Range(interval.x, interval.y);
    }

    // Update is called once per frame
    void Update()
    {
        _currentTimer -= Time.deltaTime;
        if (_currentTimer <= 0)
        {
            executeOnTick?.Invoke();
            _currentTimer = Random.Range(interval.x, interval.y);
        }
    }
}
