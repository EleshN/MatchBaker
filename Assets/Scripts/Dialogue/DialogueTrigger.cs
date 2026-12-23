using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DialogueTrigger : MonoBehaviour
{
    public Dialogue dialogue;

    public int currentSentence = -1;

    [SerializeField] List<Sound> sounds;

    [SerializeField] public Animator CallBackAnimator;

    [Header("Events")]
    [SerializeField] UnityEvent invokeOnStart;
    [SerializeField] UnityEvent invokeOnEnd;
    [SerializeField] UnityEvent invokeOnFinishAllDialogue;

    private float _currCooldown;
    private float Cooldown = .25f;

    /// <summary>
    /// Usually, dialogue just enables and disables player
    /// Sometimes, like with shopnpcs or certain cutscenes, you want to enable them later
    /// In those cases, set this to false. But make sure to enable the player later! Otherwise they will be STUCK!
    /// </summary>
    public bool enableOnEndDialogue = true;

    public void triggerAllDialogue()
    {
        if (_currCooldown <= 0 && !DialogueManager.instance.InDialogue())
        {
            invokeOnStart?.Invoke();
            if (sounds.Count > 0)
            {
                AudioManager.instance.playRandomSound(sounds, transform);
            }
            DialogueManager.instance.startDialogue(dialogue, this);
        }
    }

    public void triggerDialogue(int x) // Only give manager a specific dialogue box
    {
        invokeOnStart?.Invoke();
        //print("Triggering dialogue on sentence " + x + " from object " + gameObject.name);
        currentSentence = x;
        if (sounds.Count > 0)
        {
            AudioManager.instance.playRandomSound(sounds, transform);
        }
        Dialogue d = new Dialogue();
        d.sentences[0] = dialogue.sentences[x];

        DialogueManager.instance.startDialogue(d, this);
    }

    void Update()
    {
        if (_currCooldown >= 0)
        {
            _currCooldown -= Time.deltaTime;
        }
    }



    public void triggerDialogue()
    {
        triggerDialogue(currentSentence + 1);
    }

    public event System.Action Finished;

    public void endDialogue()
    {
        _currCooldown = Cooldown;
        invokeOnEnd?.Invoke();
        Finished?.Invoke();
        if (currentSentence == dialogue.sentences.Length - 1)
        {
            invokeOnFinishAllDialogue?.Invoke();
        }
    }
}
