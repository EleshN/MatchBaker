using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PlatformerGroundedEnemy : MonoBehaviour
{
    [Header("Behavior")]
    [SerializeField] float walkSpeed = 2;
    [SerializeField] float walkSeconds = 4;
    [SerializeField] float stopSeconds = 1;
    private float _currentStateSeconds;
    [SerializeField] float playerTrackingSpeed = 4;

    [Header("Behavioral Toggles")]
    [SerializeField] bool facesRight = true;
    [SerializeField] bool shouldWallBump = true;
    [SerializeField] bool shouldAvoidEdges;
    [SerializeField] bool shouldTrackPlayer;
    private GameObject _player;
    private float _ogWalkSpeed;

    [Header("Parameters")]
    [SerializeField] LayerMask platformLayerMask;
    [SerializeField] float wallSightDist = .1f;
    [SerializeField] float edgeDetectionDist = 1.1f;
    [SerializeField] float PlayerDetectionDistance = 6f;
    [SerializeField] float minFlipWait = .5f;
    private float _currFlipWait = 0;
    private Rigidbody2D _rb;
    private Collider2D _enemyCollider;

    private enum PlatformerEnemyState
    {
        WALKING, STILL
    }
    private PlatformerEnemyState _currentState = PlatformerEnemyState.WALKING;

    // Start is called before the first frame update
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _enemyCollider = GetComponent<Collider2D>();
        if (shouldTrackPlayer)
        {
            _ogWalkSpeed = walkSpeed;
            _player = GameObject.FindGameObjectWithTag("Player");
        }

        //Set correct initial state seconds
        switch (_currentState)
        {
            case PlatformerEnemyState.WALKING:
                _currentStateSeconds = walkSeconds;
                break;
            case PlatformerEnemyState.STILL:
                _currentStateSeconds = stopSeconds;
                break;
        }

    }

    // Update is called once per frame
    void Update()
    {
        switch (_currentState)
        {
            case PlatformerEnemyState.WALKING:
                float direction = facesRight ? 1 : -1;
                _rb.velocity = new Vector3(direction * walkSpeed * CustomUtility.ScaleToDir(transform), _rb.velocity.y);
                _currentStateSeconds -= Time.deltaTime;
                if (_currentStateSeconds <= 0)
                {
                    _rb.velocity = Vector2.zero;
                    _currentStateSeconds = stopSeconds;
                    _currentState = PlatformerEnemyState.STILL;
                }
                break;
            case PlatformerEnemyState.STILL:
                _currentStateSeconds -= Time.deltaTime;
                if (_currentStateSeconds <= 0)
                {
                    _currentStateSeconds = walkSeconds;
                    _currentState = PlatformerEnemyState.WALKING;
                }
                break;
        }

        if (_currFlipWait > 0)
        {
            _currFlipWait -= Time.deltaTime;
        }

        //The way these are ordered will determine the highest priority for enemy direction
        //A check going after another gives it a higher priority,
        //So, for example, if avoid edges is after track player, the player cannot lure enemies
        //  off of a ledge, whereas if track player is last, the player can lure an enemy off a ledge,
        //  as tracking the player will be prioritized over detecting a ledge.
        if (shouldTrackPlayer)
        {
            FollowPlayer();
        }
        if (shouldAvoidEdges)
        {
            EdgeCheck();
        }
        if (shouldWallBump)
        {
            WallBumpCheck();
        }

    }

    private void WallBumpCheck()
    {
        //This only detects walls from the center of the enemy.
        //Feel free to add more raycasts at different heights if you need, for example, really tall enemies that still turn around 
        //  when they walk into a wall with their feet or head
        Vector2 rayCastOrigin = new Vector2(
            _enemyCollider.bounds.center.x + _enemyCollider.bounds.extents.x
                * (facesRight ? 1 : -1) * CustomUtility.ScaleToDir(transform),
            _enemyCollider.bounds.center.y
        );

        Vector2 rayCastDirection = (facesRight ? 1 : -1) * CustomUtility.ScaleToDir(transform) * Vector2.right;

        RaycastHit2D raycastHit = Physics2D.Raycast(rayCastOrigin, rayCastDirection, wallSightDist, platformLayerMask);
        Color rayColor = raycastHit ? Color.green : Color.red;
        Debug.DrawRay(rayCastOrigin, rayCastDirection, rayColor);
        if (rayColor == Color.green)
        {
            //Turn around
            FlipMe();
        }
    }

    private void EdgeCheck()
    {
        Vector2 rayCastOrigin = new Vector2(
            _enemyCollider.bounds.center.x + _enemyCollider.bounds.extents.x
                * (facesRight ? 1 : -1) * CustomUtility.ScaleToDir(transform) * edgeDetectionDist,
            _enemyCollider.bounds.center.y - _enemyCollider.bounds.extents.y
        );

        RaycastHit2D raycastHit = Physics2D.Raycast(rayCastOrigin, Vector2.down, wallSightDist, platformLayerMask);
        Color rayColor = raycastHit ? Color.green : Color.red;
        Debug.DrawRay(rayCastOrigin, Vector2.down, rayColor);
        if (rayColor == Color.red)
        {
            //Turn around
            FlipMe();
        }
    }

    private void FollowPlayer()
    {
        if (Vector2.Distance(transform.position, _player.transform.position) < PlayerDetectionDistance)
        {
            float direction = -1 * (facesRight ? 1 : -1);
            //First: flip to face the player if we need to
            if (_player.transform.position.x > transform.position.x)
            {
                //Player is to the right of the enemy
                direction = 1;
            }
            if ((direction < 0 && transform.localScale.x > 0) || (direction > 0 && transform.localScale.x < 0))
            {
                FlipMe();
            }

            walkSpeed = playerTrackingSpeed;
            //Prevent enemy from stopping if it's tracking player
            if (_currentState == PlatformerEnemyState.WALKING)
            {
                _currentStateSeconds += Time.deltaTime;
            }
        }
        else
        {
            walkSpeed = _ogWalkSpeed;
        }
    }

    private void FlipMe()
    {
        if (_currFlipWait <= 0)
        {
            transform.localScale = new Vector3(
                -1 * transform.localScale.x,
                transform.localScale.y,
                transform.localScale.z
            );
            _currFlipWait = minFlipWait;
        }
    }
}
