using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class TrackObject : MonoBehaviour
{
    [Header("Basic Params")]
    [SerializeField] public float speed = 1;
    [SerializeField] public float moveTime = 5;
    [SerializeField] public float waitTime = 1;
    [SerializeField] public GameObject target;
    [SerializeField] public float followRadius;
    [SerializeField] private TrackerState _currentState = TrackerState.MOVING;

    [Header("Finding the Target")]
    [SerializeField] float maxDistanceToBeCloseEnough = .1f;
    [SerializeField] UnityEvent executeOnCloseEnough;
    [SerializeField] float executeOnCloseEnoughCooldown = .5f;
    private float _currCloseEnoughCooldown;

    [Header("Advanced Params")]
    [SerializeField] public LayerMask obstacleLayerMask;
    [SerializeField] bool facesRight;
    [SerializeField] float spriteStartingAngle;
    [SerializeField] SpriteRotateModes spriteRotateMode = SpriteRotateModes.NONE;
    [SerializeField] ObstacleDetectionModes obstacleDetectionMode = ObstacleDetectionModes.NONE;

    public enum TrackerState { MOVING, WAITING }
    private enum SpriteRotateModes { FLIP, ROTATE, NONE }
    private enum ObstacleDetectionModes { RAYCAST, POINTCAST, NONE }

    private float _currentStateSeconds;

    //TODO: a function that either points the object towards the target or flips it to face the target

    private Vector2 _currentTargetPoint;

    //Non-serialized params
    int MAXTARGETTRIES = 25;
    float OBSTACLEPOINTCASTRADIUS = .25f;
    float RAYCASTLENGTH = 5;
    float MINIMUMFLIPWAIT = .25f;
    private float _currFlipSeconds = 0;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        switch (_currentState)
        {
            case TrackerState.MOVING:
                //Move towards the target physically
                transform.position = Vector2.MoveTowards(transform.position, _currentTargetPoint, speed * Time.deltaTime);
                //If we're close enough, process that!
                if (_currCloseEnoughCooldown <= 0 &&
                    Vector2.Distance(transform.position, _currentTargetPoint) < maxDistanceToBeCloseEnough)
                {
                    executeOnCloseEnough?.Invoke();
                    _currCloseEnoughCooldown = executeOnCloseEnoughCooldown;
                }
                else if (_currCloseEnoughCooldown > 0)
                {
                    _currCloseEnoughCooldown -= Time.deltaTime;
                }
                //Rotate towards the target
                RotateTowardsTarget();
                //Do state processing
                _currentStateSeconds -= Time.deltaTime;
                if (_currentStateSeconds <= 0)
                {
                    _currentState = TrackerState.WAITING;
                    _currentStateSeconds = waitTime;
                }
                break;
            case TrackerState.WAITING:
                _currentStateSeconds -= Time.deltaTime;
                if (_currentStateSeconds <= 0)
                {
                    _currentState = TrackerState.MOVING;
                    _currentStateSeconds = moveTime;
                }
                break;
        }
    }

    private void RotateTowardsTarget()
    {
        switch (spriteRotateMode)
        {
            case SpriteRotateModes.NONE:
                break;
            case SpriteRotateModes.FLIP:
                if (_currFlipSeconds <= 0)
                {
                    float beforeScale = transform.localScale.x;
                    CustomUtility.FlipToFaceX(transform, _currentTargetPoint, facesRight);
                    float afterscale = transform.localScale.x;
                    if (beforeScale != afterscale)
                    {
                        //We flipped
                        _currFlipSeconds = MINIMUMFLIPWAIT;
                    }
                }
                else
                {
                    _currFlipSeconds -= Time.deltaTime;
                }
                break;
            case SpriteRotateModes.ROTATE:
                CustomUtility.RotateToFace(transform, spriteStartingAngle, _currentTargetPoint);
                break;
        }
    }

    public void ChooseTargetDiff(int tries = 0)
    {
        if (tries > MAXTARGETTRIES)
        {
            //Prevent infinite looping in a situation where there are no / very few viable targets
            return;
        }

        //Choose a spot to track to
        // Pick a random angle in radians
        float angle = Random.Range(0f, Mathf.PI * 2f);
        // Get offset at that angle and distance
        Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle),
            transform.position.z - target.transform.position.z) * followRadius;
        // Return final position
        Vector3 trypoint = target.transform.position + offset;

        //Detect possible obstacles
        switch (obstacleDetectionMode)
        {
            case ObstacleDetectionModes.NONE:
                break;
            case ObstacleDetectionModes.RAYCAST:
                RaycastHit2D obstacleHitRay = Physics2D.Raycast(transform.position, (trypoint - transform.position), RAYCASTLENGTH, obstacleLayerMask);
                if (obstacleHitRay)
                {
                    //try again
                    ChooseTargetDiff(tries++);
                    return;
                }
                break;
            case ObstacleDetectionModes.POINTCAST:
                RaycastHit2D obstacleHitPoint = Physics2D.CircleCast(trypoint, OBSTACLEPOINTCASTRADIUS, Vector2.zero, 0f, obstacleLayerMask);
                if (obstacleHitPoint)
                {
                    //try again
                    ChooseTargetDiff(tries++);
                    return;
                }
                break;
        }

        _currentTargetPoint = trypoint;
    }
}
