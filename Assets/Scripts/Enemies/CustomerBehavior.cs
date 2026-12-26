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
    float mwahWiggleDistance = 0.15f;

    [SerializeField]
    float mwahWiggleFrequency = 3f;

    [SerializeField]
    float matchedWalkTime = 4f;

    [SerializeField]
    float visualChangeCooldown = 0.5f;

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
    Vector3 mwahSpot;
    float mwahApproachSpeed;
    float mwahFacing;
    bool mwahArrived;
    float mwahTimer;
    Vector3 matchedDirection;

    static readonly int StandAnim = Animator.StringToHash("Stand");
    static readonly int WalkAnim = Animator.StringToHash("Walk");
    const float MoveEpsilon = 0.0001f;

    Animator animator;
    SpriteRenderer spriteRenderer;
    Vector3 lastPosition;
    int currentAnim;
    float nextVisualChangeTime;


    void Awake()
    {
        state = CustomerState.WANDERING;
        wanderOrigin = transform.position;
        player = FindFirstObjectByType<TopDownPlayerMovement>();

        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        lastPosition = transform.position;
        currentAnim = StandAnim;

        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (!body)
        {
            body = gameObject.AddComponent<Rigidbody2D>();
        }
        body.bodyType = RigidbodyType2D.Dynamic;
        body.gravityScale = 0f;
        body.freezeRotation = true;
    }

    public void InitializeLineWaiter(LineBehavior.NPCType betrothed, string betrothedFood)
    {
        LoverType = betrothed;
        LoverFavoriteFood = FoodManager.instance.NameToFood(betrothedFood);
        DialogueTrigger trigger = DialogueClickSystem.GetComponent<DialogueTrigger>();
        trigger.dialogue.sentences[0] = DialogueFragments.lookups[(int)betrothed + 1] + betrothedFood;
        trigger.Finished += OnOrderHeard;
        DialogueClickSystem.SetActive(true);
        ThoughtBubble.SetActive(false);
        ThoughtbubbleFood.SetActive(false);
    }

    void OnOrderHeard()
    {
        if (OrderManager.instance)
        {
            OrderManager.instance.AddOrder(this);
        }
    }

    void OnEnable()
    {
        FoodManager.FoodTrashed += OnFoodTrashed;
    }

    void OnDisable()
    {
        FoodManager.FoodTrashed -= OnFoodTrashed;
    }

    void OnFoodTrashed(ScriptableFood left, ScriptableFood right)
    {
        if (state == CustomerState.BAITED && (WantsFood(left) || WantsFood(right)))
        {
            state = CustomerState.WANDERING;
            isWalking = false;
            wanderStateTimer = 0f;
            wanderOrigin = transform.position;
        }
    }

    bool WantsFood(ScriptableFood food)
    {
        return food && favoriteFood && food.MyType != ScriptableFood.FoodType.NONE && food.MyType == favoriteFood.MyType;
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
                if (!mwahArrived)
                {
                    transform.position = Vector3.MoveTowards(transform.position, mwahSpot, mwahApproachSpeed * Time.deltaTime);
                    if (transform.position == mwahSpot)
                    {
                        mwahArrived = true;
                        mwahTimer = 0f;
                        Face(mwahFacing);
                    }
                }
                else
                {
                    mwahTimer += Time.deltaTime;
                    float wiggle = Mathf.Sin(mwahTimer * mwahWiggleFrequency * 2f * Mathf.PI) * mwahWiggleDistance;
                    transform.position = mwahSpot + Vector3.right * wiggle;
                }
                break;
            case CustomerState.MATCHED:
                transform.position += matchedDirection * speed * Time.deltaTime;
                break;
        }
    }

    void LateUpdate()
    {
        Vector3 delta = transform.position - lastPosition;
        lastPosition = transform.position;

        if (Time.time < nextVisualChangeTime)
        {
            return;
        }

        bool moving = state == CustomerState.MWAH || delta.sqrMagnitude > MoveEpsilon * MoveEpsilon;
        bool changed = PlayAnim(moving ? WalkAnim : StandAnim);

        bool wiggling = state == CustomerState.MWAH && mwahArrived;
        if (spriteRenderer && moving && !wiggling && Mathf.Abs(delta.x) > MoveEpsilon)
        {
            bool wasFlipped = spriteRenderer.flipX;
            Face(delta.x);
            changed |= spriteRenderer.flipX != wasFlipped;
        }

        if (changed)
        {
            nextVisualChangeTime = Time.time + visualChangeCooldown;
        }
    }

    bool PlayAnim(int anim)
    {
        if (!animator || anim == currentAnim)
        {
            return false;
        }
        currentAnim = anim;
        animator.Play(anim);
        return true;
    }

    public void Face(float xDirection)
    {
        if (spriteRenderer)
        {
            spriteRenderer.flipX = xDirection > 0f;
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

    public void StartMwah(Vector3 spot, float approachSpeed, float facing)
    {
        state = CustomerState.MWAH;
        mwahSpot = spot;
        mwahApproachSpeed = approachSpeed;
        mwahFacing = facing;
        mwahArrived = false;
        nextVisualChangeTime = 0f;
    }

    public bool HasReachedMwahSpot()
    {
        return state == CustomerState.MWAH && mwahArrived;
    }

    public void Match(Vector3 exitDirection)
    {
        state = CustomerState.MATCHED;
        matchedDirection = exitDirection.normalized;
        nextVisualChangeTime = 0f;
        Destroy(gameObject, matchedWalkTime);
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