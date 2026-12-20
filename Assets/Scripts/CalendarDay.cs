using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class CalendarDay : MonoBehaviour
{


    private Image door;

    [SerializeField]
    private Image littleGuy;

    private TextMeshProUGUI text;

    [SerializeField]
    private Sprite openDoor;

    [SerializeField]
    private Sprite closedDoor;



    [SerializeField]
    private int level;
    private bool open = false;

    void OnEnable()
    {
        SaveData.LevelCompleted += CheckOpen;
    }

    void OnDisable()
    {
        SaveData.LevelCompleted -= CheckOpen;
    }

    // Start is called before the first frame update
    void Start()
    {
        // uncomment when moving into main menu...
        // DontDestroyOnLoad(gameObject);
        door = GetComponent<Image>();
        text = GetComponentInChildren<TextMeshProUGUI>();
        text.SetText(level.ToString());
        CheckOpen();

    }

    public void CheckOpen()
    {
        this.open = SaveData.IsLevelCompleted(level);
        door.sprite = open ? openDoor : closedDoor;
        littleGuy.gameObject.SetActive(open);
        text.gameObject.SetActive(!open);
    }

    // make these buttons that call level loaders..

}
