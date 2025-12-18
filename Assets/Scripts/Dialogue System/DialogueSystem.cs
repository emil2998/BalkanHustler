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

    [Header("Typewriter Effect")]
    private float typingSpeed = 0.05f;
    private int currentLine = 0;
    private bool isTyping = false;

    private int currentDialogueLine = 0;
    private int currentNameLine = 0;


    private bool canStartDialogue;
    private bool wantToInteract;
    private bool isDialogueInProgress;
    private bool hasStartedNextLine;
    void Start()
    {
        canStartDialogue = false;
        wantToInteract = false;
        isDialogueInProgress = false;
        hasStartedNextLine = false;
        dialoguePanel.SetActive(false);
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

    public void InteractInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            wantToInteract = true;
        }
        else if (context.canceled)
        {
            wantToInteract = false;
        }
    }

    public void OnInteractButtonInputDown()
    {
        wantToInteract = true;
    }

    public void OnInteractButtonInputUp()
    {
        wantToInteract = false;
    }

    private void Update()
    {
        if (wantToInteract && canStartDialogue && !isDialogueInProgress)
        {
            StartDialogue();
        }
        else if (!wantToInteract || !canStartDialogue)
        {
            StopDialogue();
        }

        if(wantToInteract && isDialogueInProgress && !isTyping && !hasStartedNextLine)
        {
            hasStartedNextLine = true;
            NextLine();
        }
    }
    void StartDialogue()
    {
        isDialogueInProgress = true;
        currentDialogueLine = 0;
        currentNameLine = 0;
        dialoguePanel.SetActive(true);
        ShowLine();
    }

    private void StopDialogue()
    {
        isDialogueInProgress = false;
        dialoguePanel.SetActive(false);
    }

    void ShowLine()
    {
        if (currentDialogueLine < dialogueLines.Length && currentNameLine < speakerNames.Length)
        {
            dialogueText.text = dialogueLines[currentDialogueLine];
            playerNameText.text = speakerNames[currentNameLine];

            StopAllCoroutines();
            StartCoroutine(TypeLine(dialogueLines[currentLine]));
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
        dialoguePanel.SetActive(false);
        currentDialogueLine = 0;
        currentNameLine = 0;
    }

    System.Collections.IEnumerator TypeLine(string line)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char c in line)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
        isTyping = false;
        hasStartedNextLine = false;
    }
}
