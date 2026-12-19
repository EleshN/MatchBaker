using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatchEnemy : MonoBehaviour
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


    // Start is called before the first frame update
    void Start()
    {
        state = EnemyState.WANDERING;
        wanderOrigin = transform.position;
        player = GameObject.Find("Player");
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
                // TODO: have some sort of central line queue. alert all enemies
                // in line when they can move forward and remove/start serving
                // the one at the front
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

    // TODO: switch to baited state when in player collision box

    // TODO: maybe remove baited state when really far away from player
    // (or maybe there's some other way to do this)
}
