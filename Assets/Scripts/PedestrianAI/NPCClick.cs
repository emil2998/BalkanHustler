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
            raycaster.enabled = true;
        }
        else
        {
            raycaster.enabled = false;
        }

#else
        if (Application.platform == RuntimePlatform.Android)
        {
           raycaster.enabled = true;
        }           
        else
        {
           raycaster.enabled = false;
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

