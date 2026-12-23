using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OrderManager : MonoBehaviour
{
    public static OrderManager instance;

    [SerializeField]
    Sprite greenBanner;

    [SerializeField]
    Sprite redBanner;

    [SerializeField]
    int maxOrders = 3;

    [SerializeField]
    bool rightSide = false;

    [SerializeField]
    Vector2 referenceResolution = new Vector2(1920, 1080);

    [SerializeField]
    Vector2 bannerSize = new Vector2(330, 216);

    [SerializeField]
    float bannerSpacing = 24f;

    [SerializeField]
    float edgeMargin = 40f;

    [SerializeField]
    int canvasSortingOrder = 10;

    [SerializeField]
    float slideSharpness = 10f;

    [SerializeField]
    float hiddenGap = 20f;

    [SerializeField]
    Rect npcArea = new Rect(0.06f, 0.24f, 0.46f, 0.72f);

    [SerializeField]
    Rect foodArea = new Rect(0.52f, 0.32f, 0.42f, 0.56f);

    class Order
    {
        public CustomerBehavior requester;
        public GameObject banner;
        public Image background;
        public RectTransform rect;
        public Vector2 target;
    }

    readonly List<Order> orders = new List<Order>();
    readonly List<Order> leaving = new List<Order>();
    RectTransform root;
    LineBehavior line;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }
        BuildCanvas();
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    void BuildCanvas()
    {
        GameObject canvasObject = new GameObject("OrderCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = canvasSortingOrder;

        DialogueManager dialogue = FindFirstObjectByType<DialogueManager>(FindObjectsInactive.Include);
        Canvas dialogueCanvas = dialogue && dialogue.box ? dialogue.box.GetComponentInParent<Canvas>(true) : null;
        if (dialogueCanvas)
        {
            dialogueCanvas = dialogueCanvas.rootCanvas;
            canvas.renderMode = dialogueCanvas.renderMode;
            canvas.worldCamera = dialogueCanvas.worldCamera;
            canvas.planeDistance = dialogueCanvas.planeDistance;
            canvas.sortingLayerID = dialogueCanvas.sortingLayerID;
            canvas.sortingOrder = dialogueCanvas.sortingOrder - 1;
        }

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = referenceResolution;
        scaler.matchWidthOrHeight = 0.5f;

        root = (RectTransform)canvasObject.transform;
    }

    public bool HasOrder(CustomerBehavior requester)
    {
        return orders.Exists(o => o.requester == requester);
    }

    public void AddOrder(CustomerBehavior requester)
    {
        PruneMissing();
        if (!requester || HasOrder(requester) || orders.Count >= maxOrders)
        {
            return;
        }

        Order order = new Order { requester = requester };
        order.banner = new GameObject("Order_" + requester.LoverType, typeof(RectTransform), typeof(Image));
        order.banner.transform.SetParent(root, false);

        order.background = order.banner.GetComponent<Image>();
        order.background.preserveAspect = true;
        order.background.raycastTarget = false;
        bool lastWasGreen = orders.Count > 0 && orders[orders.Count - 1].background.sprite == greenBanner;
        order.background.sprite = lastWasGreen ? redBanner : greenBanner;

        order.rect = (RectTransform)order.banner.transform;
        order.rect.sizeDelta = bannerSize;
        float pivotX = rightSide ? 1f : 0f;
        order.rect.anchorMin = order.rect.anchorMax = new Vector2(pivotX, 1f);
        order.rect.pivot = new Vector2(pivotX, 1f);

        AddPicture(order.banner.transform, "NPC", NpcSprite(requester.LoverType), npcArea);
        AddPicture(order.banner.transform, "Food", requester.LoverFavoriteFood ? requester.LoverFavoriteFood.CookedImage : null, foodArea);

        orders.Add(order);
        Relayout();
        order.rect.anchoredPosition = new Vector2(order.target.x, HiddenY());
    }

    public void RemoveOrder(CustomerBehavior requester)
    {
        Order order = orders.Find(o => o.requester == requester);
        if (order != null)
        {
            Leave(order);
        }
        PruneMissing();
        Relayout();
    }

    void PruneMissing()
    {
        for (int i = orders.Count - 1; i >= 0; i--)
        {
            if (!orders[i].requester)
            {
                Leave(orders[i]);
            }
        }
    }

    void Leave(Order order)
    {
        orders.Remove(order);
        order.target = new Vector2(order.rect.anchoredPosition.x, HiddenY());
        leaving.Add(order);
    }

    float HiddenY()
    {
        return bannerSize.y + hiddenGap;
    }

    void Update()
    {
        float t = 1f - Mathf.Exp(-slideSharpness * Time.deltaTime);
        foreach (Order order in orders)
        {
            order.rect.anchoredPosition = Vector2.Lerp(order.rect.anchoredPosition, order.target, t);
        }
        for (int i = leaving.Count - 1; i >= 0; i--)
        {
            Order order = leaving[i];
            order.rect.anchoredPosition = Vector2.Lerp(order.rect.anchoredPosition, order.target, t);
            if (order.target.y - order.rect.anchoredPosition.y < 1f)
            {
                Destroy(order.banner);
                leaving.RemoveAt(i);
            }
        }
    }

    void Relayout()
    {
        float x = edgeMargin;
        for (int i = 0; i < orders.Count; i++)
        {
            orders[i].target = new Vector2(rightSide ? -x : x, 0f);
            x += bannerSize.x + bannerSpacing;
        }
    }

    Sprite NpcSprite(LineBehavior.NPCType type)
    {
        if (!line)
        {
            line = FindFirstObjectByType<LineBehavior>();
        }
        if (!line)
        {
            return null;
        }
        CustomerBehavior prefab = line.CustomerTypeToPrefab(type);
        SpriteRenderer sr = prefab ? prefab.GetComponent<SpriteRenderer>() : null;
        return sr ? sr.sprite : null;
    }

    static void AddPicture(Transform parent, string name, Sprite sprite, Rect area)
    {
        GameObject picture = new GameObject(name, typeof(RectTransform), typeof(Image));
        picture.transform.SetParent(parent, false);

        RectTransform rect = (RectTransform)picture.transform;
        rect.anchorMin = area.min;
        rect.anchorMax = area.max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = picture.GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;
        image.enabled = sprite;
    }
}
