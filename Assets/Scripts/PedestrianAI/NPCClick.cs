using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public class NPCClick : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler
{

    PhysicsRaycaster raycaster;
    private void Awake()
    {
        raycaster = Camera.main.GetComponent<PhysicsRaycaster>();
#if UNITY_EDITOR
        if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
        {
            raycaster.enabled = false;
        }
        else
        {
            raycaster.enabled = true;
        }

#else
        if (Application.platform == RuntimePlatform.Android)
        {
           raycaster.enabled = false;
        }           
        else
        {
           raycaster.enabled = true;
        }          
#endif

    }
    public void OnPointerDown(PointerEventData eventData)
    {
#if UNITY_EDITOR
        if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
        {
            QuestManager.Instance.OnInteractButtonInputDown();
        }
#else
        if (Application.platform == RuntimePlatform.Android)
        {
            QuestManager.Instance.OnInteractButtonInputDown();
        }
#endif
    }

    public void OnPointerUp(PointerEventData eventData)
    {
#if UNITY_EDITOR
        if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
        {
            QuestManager.Instance.OnInteractButtonInputUp();
        }
#else
        if (Application.platform == RuntimePlatform.Android)
        {
            QuestManager.Instance.OnInteractButtonInputUp();
        }
#endif
    }
}

