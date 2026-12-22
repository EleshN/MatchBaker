using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class CalendarDay : MonoBehaviour
{


    private Image door;

    [SerializeField]
    private Image littleGuy;

    [SerializeField]
    private TextMeshProUGUI levelText;
    [SerializeField]
    private TextMeshProUGUI scoreText;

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
        levelText.SetText(level.ToString());
        CheckOpen();

    }

    public void CheckOpen()
    {
        LevelData ld = SaveData.GetLevelData();
        bool changed = open != ld.completed[level];
        open = ld.completed[level];
        scoreText.SetText(ld.scores[level].ToString());
        door.sprite = open ? openDoor : closedDoor;
        littleGuy.gameObject.SetActive(open);
        levelText.gameObject.SetActive(!open);
        scoreText.gameObject.SetActive(open);

        // play after the score object is active; Animation won't play on an inactive GameObject
        if (changed && open)
        {
            scoreText.GetComponent<Animation>().Play("Whomp");
        }
    }

    public void GoToLevel()
    {
        if (!open) return;
        LevelLoader.instance.LoadScene("Level" + level.ToString());
        
    }

    // make these buttons that call level loaders..

}
