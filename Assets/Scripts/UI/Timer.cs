using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{

  // this is buns sorgy
  [SerializeField]
  private float levelTimer = 120f;

  [SerializeField]
  Sprite bannerSprite;

  [SerializeField]
  TMP_FontAsset font;

  [SerializeField]
  Color textColor = new Color(1f, 0.98f, 0.94f, 1f);

  [SerializeField]
  Vector2 referenceResolution = new Vector2(1920, 1080);

  [SerializeField]
  Vector2 bannerSize = new Vector2(302, 140);

  [SerializeField]
  Vector2 bannerOffset = new Vector2(0, 130);

  [SerializeField]
  Rect textArea = new Rect(0.3f, 0.2f, 0.66f, 0.66f);

  [SerializeField]
  int canvasSortingOrder = 10;

  TextMeshProUGUI text;
  bool finished;

  void Start()
  {
    BuildBanner();
    Refresh();
  }

  void Update()
  {
    if (finished || LevelProgress.IsEnding())
    {
      return;
    }
    levelTimer = Mathf.Max(0f, levelTimer - Time.deltaTime);
    Refresh();
    if (levelTimer <= 0f)
    {
      finished = true;
      SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
  }

  public float TimeLeft()
  {
    return levelTimer;
  }

  void Refresh()
  {
    int seconds = Mathf.CeilToInt(levelTimer);
    text.SetText(string.Format("{0:00}:{1:00}", seconds / 60, seconds % 60));
  }

  void BuildBanner()
  {
    RectTransform root = HudCanvas.Create(transform, "TimerCanvas", referenceResolution, canvasSortingOrder);

    GameObject banner = new GameObject("TimerBanner", typeof(RectTransform), typeof(Image));
    banner.transform.SetParent(root, false);
    RectTransform rect = (RectTransform)banner.transform;
    rect.anchorMin = rect.anchorMax = new Vector2(1f, 0f);
    rect.pivot = new Vector2(1f, 0f);
    rect.sizeDelta = bannerSize;
    rect.anchoredPosition = bannerOffset;
    Image image = banner.GetComponent<Image>();
    image.sprite = bannerSprite;
    image.preserveAspect = true;
    image.raycastTarget = false;
    image.enabled = bannerSprite;

    GameObject label = new GameObject("TimerText", typeof(RectTransform), typeof(TextMeshProUGUI));
    label.transform.SetParent(banner.transform, false);
    RectTransform labelRect = (RectTransform)label.transform;
    labelRect.anchorMin = textArea.min;
    labelRect.anchorMax = textArea.max;
    labelRect.offsetMin = Vector2.zero;
    labelRect.offsetMax = Vector2.zero;

    text = label.GetComponent<TextMeshProUGUI>();
    if (font)
    {
      text.font = font;
    }
    text.color = textColor;
    text.alignment = TextAlignmentOptions.Center;
    text.enableAutoSizing = true;
    text.fontSizeMin = 10;
    text.fontSizeMax = 200;
    text.textWrappingMode = TextWrappingModes.NoWrap;
    text.raycastTarget = false;
  }

}
