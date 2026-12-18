using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerState))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlatformerPlayerMovement : MonoBehaviour
{
    [Header("Movement Params")]
    [SerializeField] public float walkSpeed;
    [SerializeField] public float maxJumpHeight;
    [SerializeField] public float minJumpHeight;
    [SerializeField] public float jumpSpeed;
    [SerializeField] public float fallSpeed;
    [SerializeField] public float peakOfJumpSpeedScale = .75f;
    [SerializeField] float coyoteTime = .25f; //The amount of time a player can be off the ground for and still jump
    [SerializeField] float jumpBufferTime = .25f; //The maximum amount of time before a player lands where they can buffer a jump
    [Header("Components")]
    [SerializeField] Animator shapeAnim; //The animator just for the shape / proportions of the object
    [SerializeField] LayerMask platformLayerMask;
    private Collider2D _playerCollider; //Player Hitbox
    private Rigidbody2D _rb;
    private PlayerState _state;

    /// <summary>
    /// Raycasts are used to determine if the player is grounded from below or roofed from above
    /// </summary>
    [Header("Raycast Parameters")]
    [SerializeField] float RayCastLength = .1f;
    //How much of the player (horizontally) do we want to register as a hit?
    //For example, at a value of .9, the middle 90% of the player would be used for ground detection.
    [SerializeField] float RayCastWidthPercentage = .8f;

    #region inputs
    private float GetWalkInput()
    {
        return InputManager.instance.MoveInput.x;
    }
    private bool GetJumpPressed()
    {
        return InputManager.instance.JumpJustPressed;
    }
    private bool GetJumpHeld()
    {
        return InputManager.instance.JumpBeingHeld;
    }
    private bool GetJumpReleased()
    {
        return InputManager.instance.JumpReleased;
    }
    #endregion
    private bool _wasWalking;
    private float _currentCoyoteTime = 0;
    private float _currentJumpBufferTime = -1;
    private Vector3 _lastGroundedPos;
    private bool _wasGrounded;
    // Start is called before the first frame update
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _playerCollider = GetComponent<Collider2D>();
        _state = GetComponent<PlayerState>();
        //Don't grab animator here as it is assumed there will be multiple
    }

    // Update is called once per frame
    void Update()
    {
        //Handle Coyote Time
        if (_currentCoyoteTime >= 0 && _currentCoyoteTime < coyoteTime)
        {
            _currentCoyoteTime += Time.deltaTime;
        }
        if (_currentJumpBufferTime >= 0 && _currentJumpBufferTime < jumpBufferTime)
        {
            _currentJumpBufferTime += Time.deltaTime;
        }

        //See if we're falling
        if (_state.IsFalling())
        {
            shapeAnim.SetBool("Dropping", true);
        }
        else
        {
            shapeAnim.SetBool("Dropping", false);
        }

        Walk(GetWalkInput());

        StartJump(); //This only starts a jump under the right circumstances  
        Jump();
    }

    private void Walk(float xAxis)
    {
        if (xAxis != 0
            && _state.CanWalk())
        {
            _wasWalking = true;

            //Walk left / walk right
            if (IsGrounded())
            {
                /*Player moves horizontally even if they are airborne,
                but the animator / state machine consider it as jumping or falling*/
                shapeAnim.SetBool("Walking", true);
            }
            else
            {
                shapeAnim.SetBool("Walking", false);
            }

            //Don't slow player down
            if ((xAxis > 0 && _rb.velocity.x > xAxis * walkSpeed)
                || (xAxis < 0 && _rb.velocity.x < xAxis * walkSpeed))
            {
                if (!_wasWalking)
                {
                    _rb.velocity += new Vector2(xAxis * walkSpeed, 0);
                }
            }
            else
            {
                _rb.velocity = new Vector2(xAxis * walkSpeed, _rb.velocity.y);
            }
            //Assumes player sprite faces right by default
            Vector3 newScale = transform.localScale;
            if (xAxis > 0)
                newScale.x = 1 * Math.Abs(newScale.x);
            if (xAxis < 0)
                newScale.x = -1 * Math.Abs(newScale.x);
            transform.localScale = newScale;
        }
        else
        {
            shapeAnim.SetBool("Walking", false);
            if ((IsGrounded() || _wasWalking)
                && !(_state.GetState() == PlayerState.PlayerStates.STUNNED)
                && !(_state.GetState() == PlayerState.PlayerStates.DEAD)
                && !_state.GetAttacking())
            {
                //Prevents sliding
                _wasWalking = false;
                _rb.velocity = new Vector2(0, _rb.velocity.y);
            }
        }
    }

    private void StartJump()
    {
        //Run an extra check to see if it's ok to jump
        if (_state.CanJump() && GetJumpPressed() && (IsGrounded() ||
        ((_currentCoyoteTime >= 0 && _currentCoyoteTime < coyoteTime) && transform.position.y <= _lastGroundedPos.y)))
        {
            //If it is:
            _state.SetState(PlayerState.PlayerStates.JUMPING);
            shapeAnim.SetTrigger("Jump");
            shapeAnim.ResetTrigger("Land");
        }
        else if (!IsGrounded() && GetJumpPressed())
        {
            //Start jump buffering
            _currentJumpBufferTime = 0;
        }
    }

    private void Jump()
    {
        if (_state.GetState() == PlayerState.PlayerStates.JUMPING)
        {
            float heightJumped = transform.position.y - _lastGroundedPos.y;

            //Do actual jump movement
            if (heightJumped < maxJumpHeight)
            {
                _rb.velocity = new Vector2(_rb.velocity.x, jumpSpeed);
            }
            else
            {
                //Reached max jump height
                StopJumpSlow();
            }

            //Detect if we are no longer jumping
            if (
                (
                (GetJumpReleased()
                && heightJumped < maxJumpHeight
                && heightJumped > minJumpHeight) || IsRoofed())
                && _state.GetState() == PlayerState.PlayerStates.JUMPING)
            {
                StopJumpQuick();
            }
            else if (GetJumpReleased()
                && heightJumped < minJumpHeight
                && _state.GetState() == PlayerState.PlayerStates.JUMPING)
            {
                StopJumpSlow();
            }
        }
    }

    private void StopJumpQuick()
    {
        //Stops The player jump immediately, causing them to start falling as soon as the button is released.
        //Called if the player is roofed or stomps jumping via input
        _state.SetState(PlayerState.PlayerStates.FALLING);
        _rb.velocity = new Vector2(_rb.velocity.x, 0);
    }

    private void StopJumpSlow()
    {
        //stops the jump but lets the player hang in the air for awhile.
        //Called if the player jumps as high as they can
        _state.SetState(PlayerState.PlayerStates.FALLING);
        _rb.velocity *= new Vector3(1, peakOfJumpSpeedScale, 1);
    }

    private bool IsGrounded()
    {
        // Define the size of the box based on the player's collider extents
        Vector2 boxSize = new Vector2(
            _playerCollider.bounds.extents.x * 2 * RayCastWidthPercentage,
            _playerCollider.bounds.extents.x * 2 * RayCastLength
        );

        // Position the box slightly below the player to check for ground
        Vector2 boxOrigin = new Vector2(
            _playerCollider.bounds.center.x,
            _playerCollider.bounds.center.y - _playerCollider.bounds.extents.y
        );

        // Perform the BoxCast
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxOrigin, boxSize, 0f, Vector2.down, RayCastLength, platformLayerMask);

        // Determine the color for debugging the box
        Color boxColor = raycastHit.collider != null ? Color.green : Color.red;

        Color rayColor;
        if (raycastHit.collider != null)//&& rb.velocity.y <= .1)
        {
            rayColor = Color.green;
            if (_state.ShouldLand())
            {
                shapeAnim.ResetTrigger("Jump");
                _state.SetState(PlayerState.PlayerStates.IDLE);
            }
        }
        else
        {
            if (_state.GetState() == PlayerState.PlayerStates.IDLE)
            {
                _state.SetState(PlayerState.PlayerStates.FALLING);
            }

            rayColor = Color.red;
        }
        // Draw the debug box
        CustomUtility.DrawBoxCast(boxOrigin, boxSize, 0f, Vector2.down, RayCastLength, rayColor);
        bool toReturn = rayColor == Color.green;

        //Handle jump buffering
        //Jumps immediately if a jump was buffered
        if (
            (toReturn && !_wasGrounded) &&
            (_currentJumpBufferTime >= 0 && _currentJumpBufferTime < jumpBufferTime))
        {
            //If it is:
            _state.SetState(PlayerState.PlayerStates.JUMPING);
            shapeAnim.SetTrigger("Jump");
            shapeAnim.ResetTrigger("Land");
        }


        if (!toReturn && _wasGrounded)
        {
            _currentCoyoteTime = 0;
            _lastGroundedPos = transform.position;
        }
        else if (toReturn && !_wasGrounded)
        {
            _lastGroundedPos = transform.position;
            //Set when we land as well 
        }
        if (toReturn)
        {
            _wasGrounded = true;
        }
        else
        {
            _wasGrounded = false;
        }
        shapeAnim.SetBool("Grounded", toReturn);
        return (toReturn);
    }

    private bool IsRoofed()
    {
        // Define the size of the box based on the player's collider extents
        Vector2 boxSize = new Vector2(
            _playerCollider.bounds.extents.x * 2 * RayCastWidthPercentage,
            _playerCollider.bounds.extents.x * 2 * RayCastLength
        );

        // Position the box slightly below the player to check for ground
        Vector2 boxOrigin = new Vector2(
            _playerCollider.bounds.center.x,
            _playerCollider.bounds.center.y + _playerCollider.bounds.extents.y
        );

        RaycastHit2D raycastHit = Physics2D.BoxCast(boxOrigin, boxSize, 0f, Vector2.up, RayCastLength, platformLayerMask);
        Color rayColor;
        if (raycastHit.collider != null && !raycastHit.collider.gameObject.GetComponent<PlatformEffector2D>())
        //Last condition to avoid roofing on halfplats
        {
            rayColor = Color.blue; //blue to diff from the ground box
        }
        else
        {
            rayColor = Color.red;
        }
        CustomUtility.DrawBoxCast(boxOrigin, boxSize, 0f, Vector2.up, RayCastLength, rayColor);

        bool toReturn = rayColor == Color.blue;
        return toReturn;
    }
}
