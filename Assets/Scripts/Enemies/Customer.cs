using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Customer : MonoBehaviour
{
    [SerializeField]
    GameObject favoriteItem;

    [SerializeField]
    float speed = 2f;

    [SerializeField]
    Vector2 walkTime = new Vector2(0.5f, 1f);

    [SerializeField]
    Vector2 waitTime = new Vector2(1f, 2f);

    [SerializeField]
    float baitedSpeedMultiplier = 1.5f;

    GameObject player;

    enum EnemyState
    {
        WANDERING,
        BAITED,
        IN_LINE,
        SERVED,
        MATCHED
    }

    EnemyState state;

    bool isWalking;
    Vector2 walkDirection;
    float wanderStateTimer;
    Vector3 wanderOrigin;
    Vector3 lineTarget;


    // Start is called before the first frame update
    void Start()
    {
        state = EnemyState.WANDERING;
        wanderOrigin = transform.position;
        player = GameObject.Find("Player");
        Debug.Log(player);
    }

    // Update is called once per frame
    void Update()
    {
        switch (state) {
            case EnemyState.WANDERING:
                wanderStateTimer -= Time.deltaTime;
                if (wanderStateTimer <= 0f)
                {
                    isWalking = !isWalking;
                    if (isWalking)
                    {
                        walkDirection = Random.insideUnitCircle.normalized;
                        wanderStateTimer = Random.Range(walkTime.x, walkTime.y);
                    }
                    else
                    {
                        wanderStateTimer = Random.Range(waitTime.x, waitTime.y);
                    }
                }

                if (isWalking)
                {
                    Vector3 wanderOffset = transform.position + (Vector3)(walkDirection * speed * Time.deltaTime) - wanderOrigin;
                    transform.position = wanderOrigin + wanderOffset;
                }
                break;
            case EnemyState.BAITED:
                Vector3 toPlayer = player.transform.position - transform.position;
                transform.position += toPlayer.normalized * speed * baitedSpeedMultiplier * Time.deltaTime;
                break;
            case EnemyState.IN_LINE:
                transform.position = Vector3.MoveTowards(transform.position, lineTarget, speed * Time.deltaTime);
                break;
            case EnemyState.SERVED:
                // TODO: currently being served. have some sort of timer that
                // determines whether 
                break;
            case EnemyState.MATCHED:
                // TODO: idk maybe stand off to the side or something? or walk
                // off screen
                break;
        }
    }

    public void EnterLine(Vector3 target)
    {
        state = EnemyState.IN_LINE;
        lineTarget = target;
    }

    public void AdvanceInLine(Vector3 offset)
    {
        lineTarget += offset;
    }

    public void Serve()
    {
        state = EnemyState.SERVED;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // TODO: only get baited if favorite item matches player's item
        if (state == EnemyState.WANDERING && other.gameObject == player)
        {
            state = EnemyState.BAITED;
        }
    }

    // TODO: maybe remove baited state when really far away from player
    // (or maybe there's some other way to do this)
}
