using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerState : MonoBehaviour
{
    public enum PlayerStates
    {
        //IDLE covers walking
        IDLE, DASHING, STUNNED, DEAD,
        JUMPING, FALLING // These two only used by platformer
    }
    private bool isAttacking;
    private PlayerStates currentState = PlayerStates.IDLE;
    private float _currStunSeconds;
    [SerializeField] bool useDamageTint = true;
    [SerializeField] Color damageTint;
    private Color baseColor;

    void Start()
    {
        baseColor = GetComponent<SpriteRenderer>().color;
    }

    public void SetState(PlayerStates toSet)
    {
        currentState = toSet;
    }
    public PlayerStates GetState()
    {
        return currentState;
    }

    [SerializeField]
    Animator anim;

    [SerializeField]
    Rigidbody2D rb;

    void Update()
    {
        if (_currStunSeconds > 0)
        {
            _currStunSeconds -= Time.deltaTime;
            if (_currStunSeconds <= 0)
            {
                //recover from being damaged
                GetComponent<SpriteRenderer>().color = baseColor;
                currentState = PlayerStates.IDLE;
            }
        }
    }

    public bool IsFalling() //For use by 2d platformer player
    {
        return currentState == PlayerStates.FALLING
        && !isAttacking
        && rb.velocity.y < 0;
    }

    public bool CanAttack()
    {
        if (isAttacking)
        {
            return false;
        }
        switch (currentState)
        {
            case PlayerStates.IDLE:
                return true;
            case PlayerStates.DASHING:
                return false;
            case PlayerStates.STUNNED:
                return false;
            case PlayerStates.DEAD:
                return false;
            case PlayerStates.JUMPING:
                return true;
            case PlayerStates.FALLING:
                return true;
            default:
                Debug.Log("Illegal player state found: " + currentState);
                return false;
        }
    }

    public bool CanWalk()
    {
        if (isAttacking)
        {
            return false; //Modify to enable walking while attacking
        }
        switch (currentState)
        {
            case PlayerStates.IDLE:
                return true;
            case PlayerStates.DASHING:
                return false;
            case PlayerStates.STUNNED:
                return false;
            case PlayerStates.DEAD:
                return false;
            case PlayerStates.JUMPING:
                return true;
            case PlayerStates.FALLING:
                return true;
            default:
                Debug.Log("Illegal player state found: " + currentState);
                return false;
        }
    }

    public bool CanJump()
    {
        if (isAttacking)
        {
            return false; //Modify to enable jump cancelling attack
        }
        switch (currentState)
        {
            case PlayerStates.IDLE:
                return true;
            case PlayerStates.DASHING:
                return false;
            case PlayerStates.STUNNED:
                return false;
            case PlayerStates.DEAD:
                return false;
            case PlayerStates.JUMPING:
                return true; //This and the below condition might seem weird, but we also run a grounded check when we ask.
                             //If you're in this state and on the ground for a half second or something this is totally valid
            case PlayerStates.FALLING:
                return true;
            default:
                Debug.Log("Illegal player state found: " + currentState);
                return false;
        }
    }

    public bool CanDash()
    {
        if (isAttacking)
        {
            return false; //Modify to enable dashing while attacking
        }
        switch (currentState)
        {
            case PlayerStates.IDLE:
                return true;
            case PlayerStates.DASHING:
                return false;
            case PlayerStates.STUNNED:
                return false;
            case PlayerStates.DEAD:
                return false;
            case PlayerStates.JUMPING:
                return true;
            case PlayerStates.FALLING:
                return true;
            default:
                Debug.Log("Illegal player state found: " + currentState);
                return false;
        }
    }

    public bool CanBeDamaged()
    {
        if (isAttacking)
        {
            return false; //Modify to enable walking while attacking
        }
        switch (currentState)
        {
            case PlayerStates.IDLE:
                return true;
            case PlayerStates.DASHING:
                return true;
            case PlayerStates.STUNNED:
                return false; //Modify to automatically make your game a soulslike
            case PlayerStates.DEAD:
                return false;
            case PlayerStates.JUMPING:
                return true;
            case PlayerStates.FALLING:
                return true;
            default:
                Debug.Log("Illegal player state found: " + currentState);
                return false;
        }
    }

    public bool ShouldLand()
    {
        return currentState == PlayerStates.FALLING;
    }

    public bool GetAttacking()
    {
        return isAttacking;
    }

    public void SetStunned(float stunSeconds)
    {
        currentState = PlayerStates.STUNNED;
        _currStunSeconds = stunSeconds;
        GetComponent<SpriteRenderer>().color = damageTint;
    }

}
