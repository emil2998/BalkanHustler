using UnityEngine;
using UnityEngine.InputSystem;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }
    [SerializeField] private MissionArrow missionArrow;
    [SerializeField] private DialogueSystem[] allDialogueNPC;
    public bool WantToInteract { get; set; }
    private int lastCompletedQuestID = 0;
    public int CurrentActiveQuestID { get; private set; }

    [SerializeField] private GameObject questionMarkPrefab;
    private GameObject activeQuestionMark;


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
            lastCompletedQuestID = questID;
            CurrentActiveQuestID = questID + 1;
            if (CurrentActiveQuestID >= 4)
            {
                return;
            }
            missionArrow.arrowTarget = allDialogueNPC[questID].gameObject.transform;
            QuestionMarkUpdate();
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
        Debug.Log("interact drugiu true");
    }

    public void OnInteractButtonInputUp()
    {
        WantToInteract = false;
        Debug.Log("interact drugiu false");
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
}
