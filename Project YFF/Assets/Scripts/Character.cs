using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Character : MonoBehaviour
{
    [SerializeField]
    private MothershipManager m_Manager;
    private Animator animator;
    private GameObject player;

    [Header("Character")]
    public string characterName = "";
    public bool missionGiver = false;

    [Header("Animations")]
    [SerializeField]
    private AnimationClip randomIdle;
    [SerializeField]
    private AnimationClip doneTalk;
    [SerializeField]
    private AnimationClip talk;


    private float interactRadius = 7;
    private bool interactable = false;

    private bool talking = false;
    private int speechStage = 1;

    [Header("Speech Bubble")]
    [SerializeField]
    private Transform speechBubbleTransform;
    [SerializeField]
    private GameObject speechBubble;
    private SpeechBubble bubble;


    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player");
        animator = GetComponent<Animator>();
        StartCoroutine(AssScratch());
    }

    // Update is called once per frame
    void Update()
    {
        float playerDistance = (player.transform.position - transform.position).magnitude;

        if (playerDistance <= interactRadius)
        {
            interactable = true;
        }
        else
        {
            interactable = false;
        }

        if (interactable && Input.GetKeyDown(KeyCode.E))
        {
            if (speechStage == 1)
            {
                CreateBubble();
                animator.Play(talk.name);
                talking = true;
                string dialogue = Dialogue.RetrieveText(characterName, m_Manager.nextLevel, speechStage);
                bubble.SetText(dialogue);
                speechStage += 1;
            }
            else if (UtilityClass.IsBetween(speechStage, 1, Dialogue.DialogueLenght(characterName, m_Manager.nextLevel)))
            {
                if (bubble == null)
                {
                    animator.Play(talk.name);
                    talking = true;
                    CreateBubble();
                }
                string dialogue = Dialogue.RetrieveText(characterName, m_Manager.nextLevel, speechStage);
                bubble.SetText(dialogue);
                speechStage += 1;
            }
            else
            {
                talking = false;
                animator.Play(doneTalk.name, -1, 0f);
                bubble.Delete();
                bubble = null;
                if (missionGiver)
                {
                    speechStage = Dialogue.DialogueLenght(characterName, m_Manager.nextLevel);
                    SessionData.LevelIndex = m_Manager.nextLevel;
                    m_Manager.CurrentObjective = "Exit Mothership";
                }
                else
                {
                    speechStage = 1;
                }
            }
        }
    }

    private void CreateBubble()
    {
        if (bubble != null)
        {
            return;
        }
        GameObject prefabObject = Instantiate(speechBubble);
        bubble = prefabObject.GetComponent<SpeechBubble>();
        bubble.transform.SetParent(speechBubbleTransform, false);
        Dialogue.RetriveDialogue();
    }

    IEnumerator AssScratch()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(Random.Range(5, 20));
            if (!talking)
            {
                animator.Play(randomIdle.name, -1, 0f);
            }
        }
    }
}
