using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

public class CustomerBehavior : MonoBehaviour
{
    [SerializeField]
    public LineBehavior.NPCType MyType;

    [SerializeField]
    public ScriptableFood favoriteFood;

    // for testing
    [SerializeField]
    bool alwaysBaited = false;

    [SerializeField]
    float speed = 2f;

    [SerializeField]
    Vector2 walkTime = new Vector2(0.5f, 1f);

    [SerializeField]
    Vector2 waitTime = new Vector2(1f, 2f);

    [SerializeField]
    float baitedSpeedMultiplier = 1.5f;

    [SerializeField]
    float minFollowDistance = 1f;

    [SerializeField]
    GameObject ThoughtBubble;
    [SerializeField]
    GameObject ThoughtbubbleFood;

    TopDownPlayerMovement player;

    enum CustomerState
    {
        WANDERING,
        BAITED,
        IN_LINE,
        SERVED,
        MWAH,
        MATCHED
    }

    CustomerState state;

    bool isWalking;
    Vector2 walkDirection;
    float wanderStateTimer;
    Vector3 wanderOrigin;
    Vector3 lineTarget;

    [Header("Line member preferences")]
    [SerializeField]
    public ScriptableFood LoverFavoriteFood;
    [SerializeField]
    public LineBehavior.NPCType LoverType;
    [SerializeField]//Has clickable, box collider 2d, dialogue trigger
    //Starts disabled
    GameObject DialogueClickSystem;

    void Awake()
    {
        state = CustomerState.WANDERING;
        wanderOrigin = transform.position;
        player = FindFirstObjectByType<TopDownPlayerMovement>();

        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (!body)
        {
            body = gameObject.AddComponent<Rigidbody2D>();
        }
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;

        foreach (Collider2D col in GetComponents<Collider2D>())
        {
            col.isTrigger = true;
        }

    }

    public void InitializeLineWaiter(LineBehavior.NPCType betrothed, string betrothedFood)
    {
        LoverType = betrothed;
        LoverFavoriteFood = FoodManager.instance.NameToFood(betrothedFood);
        DialogueClickSystem.GetComponent<DialogueTrigger>().dialogue.sentences[0] =
            DialogueFragments.lookups[(int)betrothed + 1] + betrothedFood;
        DialogueClickSystem.SetActive(true);
        ThoughtBubble.SetActive(false);
        ThoughtBubble.SetActive(false);
    }

    void Start()
    {
        if (favoriteFood == null)
        {
            //If no fav food, get a random one
            List<ScriptableFood.FoodType> foods = FoodManager.GetDesirableFoods();
            favoriteFood = FoodManager.instance.TypeToFood(foods[Random.Range(0, foods.Count)]);
        }
        CalibrateThoughtSprite();
    }

    // Update is called once per frame
    void Update()
    {
        switch (state)
        {
            case CustomerState.WANDERING:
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

                CalibrateThoughtSprite();
                break;
            case CustomerState.BAITED:
                Vector3 toPlayer = player.transform.position - transform.position;
                if (toPlayer.magnitude > minFollowDistance)
                {
                    transform.position += toPlayer.normalized * speed * baitedSpeedMultiplier * Time.deltaTime;
                }
                break;
            case CustomerState.IN_LINE:
                transform.position = Vector3.MoveTowards(transform.position, lineTarget, speed * Time.deltaTime);
                if (Vector2.Distance(transform.position, lineTarget) < .1f)
                {
                    GetComponent<Collider2D>().enabled = false;
                    GetComponent<Collider2D>().enabled = true; //done ask
                }
                break;
            case CustomerState.SERVED:
                // TODO: currently being served. have some sort of timer that
                // determines whether 
                break;
            case CustomerState.MWAH:
                // intermediate state between served and matched
                // this is when the cutscene happens
                break;
            case CustomerState.MATCHED:
                // TODO: idk maybe stand off to the side or something? or walk
                // off screen
                break;
        }
    }

    public void EnterLine(Vector3 target)
    {
        state = CustomerState.IN_LINE;
        lineTarget = target;
    }

    public void AdvanceInLine(Vector3 offset)
    {
        lineTarget += offset;

    }

    public void ServeWithDelay(float delay)
    {
        Invoke("Serve", delay);
    }

    public void Serve()
    {
        state = CustomerState.SERVED;
    }

    public bool IsServed()
    {
        return state == CustomerState.SERVED;
    }

    public bool IsBaited()
    {
        return state == CustomerState.BAITED;
    }

    public void StartMwah()
    {
        state = CustomerState.MWAH;
    }

    public void Match()
    {
        state = CustomerState.MATCHED;
        Destroy(gameObject);
    }

    public void OnSmellFood(ScriptableFood leftFood, ScriptableFood.FoodLevel leftLevel, ScriptableFood rightFood, ScriptableFood.FoodLevel rightLevel)
    {
        if (state == CustomerState.WANDERING && (alwaysBaited || CanBaitCustomer(leftFood, leftLevel) || CanBaitCustomer(rightFood, rightLevel)))
        {
            state = CustomerState.BAITED;
        }
    }

    bool CanBaitCustomer(ScriptableFood food, ScriptableFood.FoodLevel level)
    {
        bool undercookedOrOvercooked = level == ScriptableFood.FoodLevel.RAW || level == ScriptableFood.FoodLevel.OVERCOOKED;
        return food.MyType != ScriptableFood.FoodType.NONE && food.MyType == favoriteFood.MyType && !undercookedOrOvercooked;
    }

    public void CalibrateThoughtSprite()
    {
        if (FoodManager.instance && favoriteFood)
        {
            if (FoodManager.instance.HasFood(favoriteFood.MyType))
            {
                ThoughtBubble.SetActive(true);
                ThoughtbubbleFood.GetComponent<SpriteRenderer>().sprite = favoriteFood.CookedImage;
                ThoughtbubbleFood.SetActive(true);
            }
            else
            {
                ThoughtBubble.SetActive(false);
                ThoughtBubble.SetActive(false);
            }
        }
    }

    // TODO: maybe remove baited state when really far away from player
    // (or maybe there's some other way to do this)
}
