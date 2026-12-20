using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [SerializeField]
    public TextMeshProUGUI dialogueText;
    [SerializeField]
    public Image box; //This will be the parent of all the other dialogue stuff
    //There fore we activate / deactivate this object to activate / deactivate everything

    private bool inuse = false;
    //private KeyCode next = KeyCode.Return;

    private Queue<string> sentences;
    private bool typingsentence = false;
    //TODO: allow player to turn on dialogue skipping in settings
    //Which basically makes this variable never true

    int minFrames = 10; //Wait for at least 10 frames to pass before moving to next line
    int currMinFrames;

    DialogueTrigger currentTrigger; //The object that triggered dialogue
    //Need to keep track of it so we can signal it when the dialogue ends

    public static DialogueManager instance;

    #region Bark Section
    //These are private because they will vary, and will be set by barkfactories
    private Text BarkText;
    private Image BarkBox;
    private float currentBarkFinishedSeconds = 0;
    private float maxBarkSeconds = 3f; //The max amount of seconds a bark
                                       //can stay on the screen after being
                                       //fully typed
    #endregion

    private TextMeshProUGUI currentTextInUse;
    //Will be barktext or dialoguetext depending on if we are barking

    //Stuff for dialogue speed calibration
    private float _timeToFillTextBox = 1.75f;
    private int _maxCharacters = 108;

    #region inputs
    private bool getAnyKey()
    {
        return InputManager.instance.AnyInput;
    }
    #endregion

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);
    }

    // Start is called before the first frame update
    void Start()
    {
        sentences = new Queue<string>();
        box.gameObject.SetActive(false);
        box.enabled = false;
        dialogueText.text = "";
        currentTextInUse = dialogueText;
    }

    private void Update()
    {
        if (inuse && getAnyKey() && currMinFrames <= 0 && !typingsentence)
        {
            //TODO: Maybe wait till sentence is done to let player advance? Should prob be toggle-able via menu.
            typingsentence = true;
            DisplayNextSentence();
        }
        if (currMinFrames >= 0)
        {
            currMinFrames--;
        }
    }

    //Start dialogue 
    public void startDialogue(Dialogue dialogue, DialogueTrigger newTrigger, string name)
    {
        TopDownPlayerMovement.DisableInputs();
        if (currMinFrames <= 0)
        {
            box.gameObject.SetActive(true);
            startDialogue(dialogue, newTrigger);
        }
        else
        {
            currentTrigger = newTrigger; //So we can re-enable the box
            EndDialogue();
        }
    }

    public void startDialogue(Dialogue dialogue, DialogueTrigger newTrigger)
    {
        if (currMinFrames <= 0)
        //If we are in a cutscene, don't worry about  dialogue getting triggered too fast.
        //This is because we have more control over when it happens
        {
            currentTrigger = newTrigger;
            box.gameObject.SetActive(true);
            box.enabled = true; //TODO: animation
            inuse = true;
            currentTextInUse = dialogueText;

            sentences.Clear();

            foreach (string sentence in dialogue.sentences)
            {
                string[] lines = sentence.Split('\n');
                foreach (string line in lines)
                {
                    sentences.Enqueue(line);
                }
                forceReset(); //For cutscene case
                DisplayNextSentence();
            }
        }
        else
        {
            currentTrigger = newTrigger; //So we can re-enable the box
            EndDialogue();
        }
    }

    public void DisplayNextSentence()
    {
        if (currMinFrames <= 0)
        {
            currMinFrames = minFrames;

            if (sentences.Count == 0)
            {
                EndDialogue();
                return;
            }

            string sentence = processDialogueLine(sentences.Dequeue());
            //dialogueText.text = sentence;
            StopAllCoroutines();
            StartCoroutine(TypeSentence(sentence));
        }
    }

    IEnumerator TypeSentence(string sentence)
    {
        currentTextInUse.text = "";
        float currentTimer = 0;
        char[] charArray = sentence.ToCharArray();
        int currentIndex = 0;
        while (currentIndex < charArray.Length)
        {
            currentTimer += Time.deltaTime;
            float pctg = currentTimer / _timeToFillTextBox;
            int totalNumChars = (int)(pctg * _maxCharacters);
            while (currentTextInUse.text.Length < totalNumChars && currentIndex < charArray.Length)
            {
                currentTextInUse.text += charArray[currentIndex];
                currentIndex++;
            }
            yield return null;
        }
        typingsentence = false;
    }

    public void EndDialogue()
    {
        TopDownPlayerMovement.EnableInputs();
        box.gameObject.SetActive(false);
        inuse = false;
        StopAllCoroutines();
        dialogueText.text = "";
        box.enabled = false;
        if (currentTrigger)
        {
            currentTrigger.endDialogue();
            currentTrigger = null;
        }
    }

    /// <summary>
    /// Processes a line of dialogue to support animations.
    /// Rules: If we want a line of dialogue to control the animator, put text in [brackets] in front of it.
    /// If we want to play no animation, put no text in brackets in the front of the string.
    /// If we want to set an animator trigger, make the text in brackets the trigger's name preceded by one underscore
    /// If we want to play an animation, make the text in brackets the name of that animation.
    /// </summary>
    /// <param name="line">The line as-is in the inspector.</param>
    /// <returns>The text for the line of dialogue that the dialogue should actually say, without animation instructions.</returns>
    private string processDialogueLine(string line)
    {
        string bracketsContent = "";
        string otherContent = line;

        // Check if there are brackets in the input
        var match = System.Text.RegularExpressions.Regex.Match(line, @"\[(.*?)\]");
        if (match.Success)
        {
            bracketsContent = match.Groups[1].Value;
            otherContent = line.Substring(match.Index + match.Length);
            if (bracketsContent.Substring(0, 1) == "_")
            {
                //Debug.Log("Setting trigger " + bracketsContent.Substring(1));
                currentTrigger.CallBackAnimator.SetTrigger(bracketsContent.Substring(1));
            }
            else
            {
                //Debug.Log("Playing animation " + bracketsContent);
                currentTrigger.CallBackAnimator.Play(bracketsContent);
            }
        }
        otherContent = otherContent.Replace("…", "..."); //To workaround ellipses being turned blank

        return otherContent;
    }

    public void forceReset()
    {
        currMinFrames = 0;
    }
}
