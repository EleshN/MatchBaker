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
    private Sprite[] npcSprites;



    [SerializeField]
    private int level;
    private bool open = false;
    private bool completed = false;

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
        levelText.SetText((level + 1).ToString());
        if (npcSprites != null && level >= 0 && level < npcSprites.Length && npcSprites[level])
        {
            littleGuy.sprite = npcSprites[level];
            littleGuy.preserveAspect = true;
        }
        CheckOpen();

    }

    public void CheckOpen()
    {
        LevelData ld = SaveData.GetLevelData();
        bool wasCompleted = completed;
        completed = ld.completed[level];
        open = completed || level == 0 || ld.completed[level - 1];
        scoreText.SetText(ld.scores[level].ToString());
        door.sprite = open ? openDoor : closedDoor;
        littleGuy.gameObject.SetActive(open);
        levelText.gameObject.SetActive(!completed);
        scoreText.gameObject.SetActive(completed);

        // play after the score object is active; Animation won't play on an inactive GameObject
        if (completed && !wasCompleted)
        {
            scoreText.GetComponent<Animation>().Play("Whomp");
        }
    }

    public void GoToLevel()
    {
        if (!open) return; // comment this line out if you want to be able to select any level
        LevelLoader.instance.LoadScene("Level" + (level + 1).ToString());

    }

    // make these buttons that call level loaders..

}
