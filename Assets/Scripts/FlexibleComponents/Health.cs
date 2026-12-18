using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;

public class Health : MonoBehaviour
{
    [SerializeField] int maxHealth;
    [SerializeField] int startingHealth;
    /// <summary>
    /// Optional, ui asset to represent health
    /// </summary>
    [SerializeField] Slider healthBar;
    private int _currentHealth;
    [SerializeField] UnityEvent onHit;
    [SerializeField] UnityEvent onDie;
    [SerializeField] Vector2 defaultKnockback;
    [SerializeField] bool FacesRight = true;
    [SerializeField] bool flipOnHit = true;
    [SerializeField] bool takeKnockback = true;
    [SerializeField] float playerDisableSeconds = .5f; //Only relevant for players
    [SerializeField] float iFrameSeconds = 1.5f;
    private float _currIFrameSeconds;

    public enum HealthType
    {
        PLAYER, ENEMY
    }
    [SerializeField] public HealthType myHealthType;

    // Start is called before the first frame update
    void Start()
    {
        _currentHealth = startingHealth;
        _currIFrameSeconds = 0;
        if (healthBar)
        {
            healthBar.minValue = 0;
            healthBar.maxValue = maxHealth;
            healthBar.value = startingHealth;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (_currIFrameSeconds > 0)
        {
            _currIFrameSeconds -= Time.deltaTime;
            if (_currIFrameSeconds <= 0)
            {
                //"Flicker" sprite to re-trigger collision if we are on an enemy hitbox
                GetComponent<Collider2D>().enabled = false;
                GetComponent<Collider2D>().enabled = true;
            }
        }
    }

    public void GetHit(int damage, GameObject source)
    {
        GetHit(damage, source, new Vector2(1, 1));
    }

    public void GetHit(int damage, GameObject source, Vector2 knockBackMult)
    {
        if (_currIFrameSeconds <= 0)
        {
            _currIFrameSeconds = iFrameSeconds;
            TakeKnockback(source.transform, defaultKnockback);
            SetHealth(_currentHealth -= damage);
            if (GetComponent<PlayerState>())
            {
                GetComponent<PlayerState>().SetStunned(playerDisableSeconds);
            }
        }
    }

    public void SampleHit(Transform hitBy)
    {

    }

    public void SampleDeath()
    {
        Destroy(gameObject);
    }

    private void SetHealth(int newHealth)
    {
        _currentHealth = newHealth;
        if (healthBar)
        {
            healthBar.value = Math.Clamp(_currentHealth, 0, maxHealth);
        }
        if (_currentHealth <= 0)
        {
            //Die at zero or less health
            onDie?.Invoke();
        }
        else
        {
            onHit?.Invoke();
        }
    }

    public void TakeKnockback(Transform hitBy, Vector2 hitVector)
    {
        if (flipOnHit)
        {
            //First, flip player around so they are facing the collision
            if ((hitBy.position.x > this.transform.position.x && FacesRight)
            || (!(hitBy.position.x > this.transform.position.x) && !FacesRight))
            {
                //Collision to the right of the object and it faces right
                //  or collision is to the left and it faces left
                transform.localScale = new Vector3(Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else
            {
                transform.localScale = new Vector3(-1 * Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
        }
        if (takeKnockback)
        {
            GetComponent<Rigidbody2D>().velocity = new Vector2(hitVector.x * -1 * transform.localScale.x, hitVector.y);
        }
    }
}
