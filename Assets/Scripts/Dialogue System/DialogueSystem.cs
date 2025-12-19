using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueSystem : MonoBehaviour
{
    [Header("UI")]
    public GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI playerNameText;
    [SerializeField] private TextMeshProUGUI ContinueText;

    [Header("Dialogue Lines")]
    [TextArea(3, 10)]
    [SerializeField] private string[] dialogueLines;
    [SerializeField] private string[] speakerNames;
    [SerializeField] private int questID = 1;
    [Header("Typewriter Effect")]
    [SerializeField] private float typingDelay= 0.05f;
    private bool isTyping = false;

    private int currentDialogueLine = 0;
    private int currentNameLine = 0;


    private bool canStartDialogue;

    private bool isDialogueInProgress;
    private bool hasStartedNextLine;
    private bool questCompleted;
    public Action<int> OnQuestCompleted;

    [SerializeField] private PlayerInput playerInput; // Your PlayerInput component
    [SerializeField] private string dialogueInteractActionName = "Interact"; // The button to allow


    void Start()
    {
        questCompleted = false;
        canStartDialogue = false;
        isDialogueInProgress = false;
        hasStartedNextLine = false;
        dialoguePanel.SetActive(false);
    }
    public void EnableDialogueInput()
    {
        // Disable all action maps except Interact
        foreach (var map in playerInput.actions.actionMaps)
        {
            map.Disable();
        }

        // Enable only the interact action
        playerInput.actions[dialogueInteractActionName].Enable();
    }

    public void DisableDialogueInput()
    {
        // Re-enable all player action maps
        foreach (var map in playerInput.actions.actionMaps)
        {
            map.Enable();
        }
    }



    public void UpdateQuestStatus(int questCompleted)
    {
        OnQuestCompleted?.Invoke(questCompleted);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerHealth player))
        {
            canStartDialogue = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out PlayerHealth player))
        {
            canStartDialogue = false;
        }
    }


    private void Update()
    {


        if (questCompleted)
        {
            
            return;
        }

        if (QuestManager.Instance.WantToInteract && canStartDialogue && !isDialogueInProgress && QuestManager.Instance.CurrentActiveQuestID == questID)
        {

            StartDialogue();
        }
 
        if(QuestManager.Instance.WantToInteract && isDialogueInProgress && !isTyping && !hasStartedNextLine)
        {
            hasStartedNextLine = true;
            NextLine();
        }
        
    }
    void StartDialogue()
    {
        EnableDialogueInput();
        isDialogueInProgress = true;
        currentDialogueLine = 0;
        currentNameLine = 0;
        dialoguePanel.SetActive(true);
        ShowLine();
    }

    void ShowLine()
    {
        if (currentDialogueLine < dialogueLines.Length && currentNameLine < speakerNames.Length)
        {
            dialogueText.text = dialogueLines[currentDialogueLine];
            playerNameText.text = speakerNames[currentNameLine];

            StopAllCoroutines();
            StartCoroutine(TypeLine(dialogueLines[currentDialogueLine]));
        }
        else
        {
            EndDialogue();
        }
    }
    public void NextLine()
    {
        currentDialogueLine++;
        currentNameLine++;
        ShowLine();
    }
    void EndDialogue()
    {
        isDialogueInProgress = false;
        dialoguePanel.SetActive(false);
        currentDialogueLine =  0;
        currentNameLine = 0;
        questCompleted = true;
        UpdateQuestStatus(questID);
        DisableDialogueInput();

    }

    System.Collections.IEnumerator TypeLine(string line)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char c in line)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingDelay);
        }
        isTyping = false;
        hasStartedNextLine = false;
    }
}
