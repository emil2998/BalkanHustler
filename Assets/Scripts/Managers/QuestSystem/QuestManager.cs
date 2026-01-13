using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class QuestManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI nextMissionText; // Panel that shows next mission
    [SerializeField] private GameObject nextMissionPanel;
    public static QuestManager Instance { get; private set; }
    [SerializeField] private MissionArrow missionArrow;

    [Header("NPCs & Quests")]
    [SerializeField] private DialogueSystem[] allDialogueNPC;
    private int lastCompletedQuestID = 0;
    public int CurrentActiveQuestID { get; private set; }

    [Header("Question Mark")]
    [SerializeField] private GameObject questionMarkPrefab;
    private GameObject activeQuestionMark;

    [SerializeField] private PlayerMoney playerMoney;
    public bool WantToInteract { get; set; }

    [Header("Next Mission Messages")]
    [TextArea][SerializeField] private string[] nextMissionMessages; // one message per quest
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnEnable()
    {
        CurrentActiveQuestID = 1;
        foreach (DialogueSystem npc in allDialogueNPC)
        {
            npc.OnQuestCompleted += MissionCompleted;

        }
        UpdateNextMissionPanel();
        QuestionMarkUpdate();
    }

    private void OnDisable()
    {
        foreach (DialogueSystem npc in allDialogueNPC)
        {
            npc.OnQuestCompleted -= MissionCompleted;
        }
    }

    private void MissionCompleted(int questID)
    {
        if (questID > lastCompletedQuestID)
        {
            MissionEndPanel panel = FindFirstObjectByType<MissionEndPanel>();
            panel.ShowMissionEnd("Mission Completed!");
            AudioManager.Instance.PlaySound("MissionCompleted", transform.position);
            playerMoney.AddMoney(500);
            lastCompletedQuestID = questID;
            CurrentActiveQuestID = questID + 1;
            if (CurrentActiveQuestID >= 4)
            {
                missionArrow.enabled = false;
                activeQuestionMark.SetActive(false);
                nextMissionPanel.SetActive(false); // hide mission hint

                return;
            }
            missionArrow.arrowTarget = allDialogueNPC[questID].gameObject.transform;
            QuestionMarkUpdate();
            UpdateNextMissionPanel();
        }
    }


    public void InteractInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            WantToInteract = true;
        }
        else if (context.canceled)
        {
            WantToInteract = false;
        }
    }

    public void OnInteractButtonInputDown()
    {
        WantToInteract = true;
    }

    public void OnInteractButtonInputUp()
    {
        WantToInteract = false;
    }

    private void QuestionMarkUpdate()
    {
        // Remove previous question mark
        if (activeQuestionMark != null)
        {
            Destroy(activeQuestionMark);
        }

        if (CurrentActiveQuestID >= 1 && CurrentActiveQuestID <= allDialogueNPC.Length)
        {
            DialogueSystem activeNPC = allDialogueNPC[CurrentActiveQuestID - 1];

            // Instantiate question mark above NPC
            activeQuestionMark = Instantiate(questionMarkPrefab, activeNPC.transform.position + Vector3.up * 5f, Quaternion.identity);

            // Optional: parent it to the NPC so it follows them
            activeQuestionMark.transform.SetParent(activeNPC.transform);
            activeQuestionMark.transform.localScale = new Vector3(5f, 5f, 5f);
            // Add rotating component
            var rotator = activeQuestionMark.AddComponent<Rotator>();
            rotator.rotationSpeed = 100f;
        }
    }

    /// <summary>
    /// Updates the panel on the right side with the next mission message.
    /// Hides it if there are no more quests.
    /// </summary>
    private void UpdateNextMissionPanel()
    {
        if (nextMissionText == null || nextMissionPanel == null) return;

        if (CurrentActiveQuestID <= nextMissionMessages.Length)
        {
            nextMissionText.text = nextMissionMessages[CurrentActiveQuestID - 1];
            nextMissionPanel.SetActive(true);
        }
        else
        {
            nextMissionText.text = "";
            nextMissionPanel.SetActive(false);
        }
    }

}
