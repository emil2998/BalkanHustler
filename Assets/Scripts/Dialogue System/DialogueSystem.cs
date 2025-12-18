using TMPro;
using UnityEngine;

public class DialogueSystem : MonoBehaviour
{
    [Header("UI")]
    public GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI playerNameText;
    [SerializeField] private TextMeshProUGUI ContinueText;
    public bool canContinue;

    [Header("Dialogue Lines")]
    [TextArea(3,10)]
    [SerializeField] private string[] dialogueLines;
    [SerializeField] private string[] speakerNames;

    [Header("Typewriter Effect")]
    private float typingSpeed = 0.05f;
    private int currentLine = 0;
    private bool isTyping = false;

    private int currentDialogueLine = 0;
    private int currentNameLine = 0;

    void Start()
    {
        dialoguePanel.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerHealth player))
        {
            StartDialogue();
        }
    }

    void StartDialogue()
    {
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
    }
}
