using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatchBehavior : MonoBehaviour
{
    [SerializeField]
    float mwahDuration = 2f;

    [Header("Approach")]
    [SerializeField]
    float approachSpeed = 8f;

    [SerializeField]
    float sideOffset = 1f;

    [Header("Camera")]
    [SerializeField]
    float zoomedSize = 2.5f;

    [SerializeField]
    float zoomDuration = 0.5f;

    [Header("Effects")]
    [SerializeField]
    Sprite kissingSprite;

    [SerializeField]
    Sprite spotlightTopSprite;

    [SerializeField]
    Sprite spotlightBottomSprite;

    [SerializeField]
    float dimAlpha = 0.7f;

    [SerializeField]
    float spotlightScale = 0.3f;

    [SerializeField]
    float spotlightFloorOffset = -0.69f;

    [SerializeField]
    float kissingScale = 0.3f;

    [SerializeField]
    Vector2 kissingOffset = new Vector2(0f, 1.25f);

    [SerializeField]
    float cameraHeightOffset;

    const int DimOrder = 100;
    const int SpotlightBottomOrder = 101;
    const int CustomerOrder = 102;
    const int SpotlightTopOrder = 103;
    const int KissingOrder = 104;
    const float DimSize = 500f;

    static Sprite whiteSprite;

    readonly List<SpriteRenderer> effects = new List<SpriteRenderer>();
    readonly List<float> effectAlphas = new List<float>();

    LineBehavior line;

    static MatchBehavior active;

    void Awake()
    {
        line = FindFirstObjectByType<LineBehavior>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("NPC"))
        {
            Debug.Log("Collided with object " + other.gameObject.name);
        }
        CustomerBehavior customer = GetComponentInParent<CustomerBehavior>();
        CustomerBehavior otherCustomer = other.gameObject.GetComponentInParent<CustomerBehavior>();
        if (otherCustomer)
        {
            if (otherCustomer.LoverType == customer.MyType && otherCustomer.LoverFavoriteFood == customer.favoriteFood)
            {
                if (customer && customer.IsBaited() && otherCustomer && otherCustomer.IsServed())
                {
                    StartCoroutine(MwahCutscene(customer, otherCustomer));
                }
            }
        }

    }
    private void OTriggerStay2D(Collider2D collision)
    {
        CustomerBehavior customer = GetComponentInParent<CustomerBehavior>();
        CustomerBehavior otherCustomer = collision.gameObject.GetComponentInParent<CustomerBehavior>();
        if (otherCustomer)
        {
            if (otherCustomer.LoverType == customer.MyType && otherCustomer.LoverFavoriteFood == customer.favoriteFood)
            {
                if (customer && customer.IsBaited() && otherCustomer && otherCustomer.IsServed())
                {
                    StartCoroutine(MwahCutscene(customer, otherCustomer));
                }
            }
        }
    }

    IEnumerator MwahCutscene(CustomerBehavior customer, CustomerBehavior otherCustomer)
    {
        //Take player's food
        FoodManager.instance.TakePlayerFood(customer.favoriteFood, ScriptableFood.FoodLevel.COOKED);

        if (active) yield break;
        active = this;
        Debug.Log($"Cutscene started by {name} with {otherCustomer.name}", this);

        Vector3 otherSpot = otherCustomer.transform.position;
        Vector3 spot = otherSpot + Vector3.right * sideOffset;
        customer.StartMwah(spot, approachSpeed, -1f);
        otherCustomer.StartMwah(otherSpot, approachSpeed, 1f);
        if (DialogueManager.instance)
        {
            DialogueManager.instance.SetDialogueEnabled(false);
        }
        TopDownPlayerMovement.DisableInputs();

        while (!customer.HasReachedMwahSpot())
        {
            yield return null;
        }

        Vector3 mid = (spot + otherSpot) / 2f;
        SpriteRenderer[] pair = { customer.GetComponent<SpriteRenderer>(), otherCustomer.GetComponent<SpriteRenderer>() };
        int[] pairOrders = new int[pair.Length];
        for (int i = 0; i < pair.Length; i++)
        {
            if (pair[i])
            {
                pairOrders[i] = pair[i].sortingOrder;
                pair[i].sortingOrder = CustomerOrder;
            }
        }
        CreateEffects(mid);

        Camera cam = Camera.main;
        CameraFollow follow = cam ? cam.GetComponent<CameraFollow>() : null;
        Vector3 camStartPos = Vector3.zero;
        float camStartSize = 0f;
        if (cam)
        {
            if (follow)
            {
                follow.enabled = false;
            }
            camStartPos = cam.transform.position;
            camStartSize = cam.orthographicSize;
        }

        Vector3 zoomPos = new Vector3(mid.x, mid.y + cameraHeightOffset, camStartPos.z);
        yield return Transition(cam, camStartPos, zoomPos, camStartSize, zoomedSize, 0f, 1f);

        yield return new WaitForSeconds(mwahDuration);

        Vector3 outPos = camStartPos;
        if (cam)
        {
            outPos = follow ? follow.getPos() : camStartPos;
            outPos.z = camStartPos.z;
        }
        yield return Transition(cam, cam ? cam.transform.position : outPos, outPos, cam ? cam.orthographicSize : camStartSize, camStartSize, 1f, 0f);
        if (follow)
        {
            follow.enabled = true;
        }

        DestroyEffects();
        for (int i = 0; i < pair.Length; i++)
        {
            if (pair[i])
            {
                pair[i].sortingOrder = pairOrders[i];
            }
        }

        TopDownPlayerMovement.EnableInputs();
        if (DialogueManager.instance)
        {
            DialogueManager.instance.SetDialogueEnabled(true);
        }
        if (OrderManager.instance)
        {
            OrderManager.instance.RemoveOrder(otherCustomer);
        }
        customer.Match(Vector3.right);
        otherCustomer.Match(Vector3.right);

        if (line)
        {
            line.MoveLineForward();
        }

        active = null;
    }

    IEnumerator Transition(Camera cam, Vector3 fromPos, Vector3 toPos, float fromSize, float toSize, float fromFade, float toFade)
    {
        float t = 0f;
        while (t < 1f)
        {
            t = zoomDuration > 0f ? Mathf.Min(t + Time.deltaTime / zoomDuration, 1f) : 1f;
            float eased = Mathf.SmoothStep(0f, 1f, t);
            if (cam)
            {
                cam.transform.position = Vector3.Lerp(fromPos, toPos, eased);
                cam.orthographicSize = Mathf.Lerp(fromSize, toSize, eased);
            }
            SetEffectsFade(Mathf.Lerp(fromFade, toFade, eased));
            yield return null;
        }
    }

    void CreateEffects(Vector3 mid)
    {
        AddEffect("MwahDim", GetWhiteSprite(), mid, DimSize, DimOrder, Color.black, dimAlpha);
        Vector3 floor = mid + Vector3.up * spotlightFloorOffset;
        AddEffect("MwahSpotlightBottom", spotlightBottomSprite, SpotlightPosition(spotlightBottomSprite, floor, false), spotlightScale, SpotlightBottomOrder, Color.white, 1f);
        AddEffect("MwahSpotlightTop", spotlightTopSprite, SpotlightPosition(spotlightTopSprite, floor, true), spotlightScale, SpotlightTopOrder, Color.white, 1f);
        AddEffect("MwahKissing", kissingSprite, mid + (Vector3)kissingOffset, kissingScale, KissingOrder, Color.white, 1f);
        SetEffectsFade(0f);
    }

    Vector3 SpotlightPosition(Sprite sprite, Vector3 floor, bool alignBottomEdge)
    {
        if (!sprite)
        {
            return floor;
        }
        Bounds b = sprite.bounds;
        float y = alignBottomEdge ? b.min.y : b.center.y;
        return floor - new Vector3(b.center.x, y, 0f) * spotlightScale;
    }

    void AddEffect(string name, Sprite sprite, Vector3 position, float scale, int order, Color color, float alpha)
    {
        Debug.Log("Adding effect " + name + " at " + position);
        if (!sprite)
        {
            return;
        }
        GameObject obj = new GameObject(name);
        obj.transform.position = position;
        obj.transform.localScale = new Vector3(scale, scale, 1f);
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = order;
        effects.Add(sr);
        effectAlphas.Add(alpha);
    }

    void SetEffectsFade(float fade)
    {
        for (int i = 0; i < effects.Count; i++)
        {
            if (effects[i])
            {
                Color c = effects[i].color;
                c.a = effectAlphas[i] * fade;
                effects[i].color = c;
            }
        }
    }

    void DestroyEffects()
    {
        foreach (SpriteRenderer sr in effects)
        {
            if (sr)
            {
                Destroy(sr.gameObject);
            }
        }
        effects.Clear();
        effectAlphas.Clear();
    }

    void OnDestroy()
    {
        DestroyEffects();
    }

    static Sprite GetWhiteSprite()
    {
        if (!whiteSprite)
        {
            Texture2D tex = Texture2D.whiteTexture;
            whiteSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width);
        }
        return whiteSprite;
    }
}
