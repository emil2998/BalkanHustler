using UnityEditor;
using UnityEngine;

public class MissionArrow : MonoBehaviour
{
    [Header("Target")]
    public Transform arrowTarget;
    public Transform playerTarget;

    [Header("UI")]
    [SerializeField] private RectTransform arrowMobile;
    [SerializeField] private RectTransform arrowPC;
    private RectTransform arrowUI;
    public float edgeOffset = 80f;

    [Header("Hide Settings")]
    public bool hideWhenClose = true;
    public float hideDistance = 5f;

    Camera cam;
    [SerializeField] private RectTransform mobileCanvas;
    [SerializeField] private RectTransform PC_Canvas;

    private RectTransform canvasRect;

    void Start()
    {

#if UNITY_EDITOR
        if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
        {
            canvasRect = mobileCanvas;
            arrowUI = arrowMobile;
        }
        else
        {
            canvasRect = PC_Canvas;
            arrowUI = arrowPC;
        }

#else
        if (Application.platform == RuntimePlatform.Android)
        {
            canvasRect = mobileCanvas;
            arrowUI = arrowMobile;
        }           
        else
        {
            canvasRect = PC_Canvas;
            arrowUI = arrowPC;
        }          
#endif
        cam = Camera.main;
    }

    void Update()
    {
        if (!arrowTarget || !arrowUI || !cam)
            return;

        float dist = Vector3.Distance(playerTarget.position, arrowTarget.position);

        if (hideWhenClose && dist < hideDistance)
        {
            arrowUI.gameObject.SetActive(false);
            return;
        }

        arrowUI.gameObject.SetActive(true);

        // Convert world position to viewport space (0–1)
        Vector3 viewportPos = cam.WorldToViewportPoint(arrowTarget.position);

        // If target is behind camera, flip direction
        if (viewportPos.z < 0)
            viewportPos *= -1;

        // Direction from screen center
        Vector2 dir = new Vector2(
            viewportPos.x - 0.5f,
            viewportPos.y - 0.5f
        );

        // Safety check
        if (dir.sqrMagnitude < 0.0001f)
            return;

        // Rotate arrow
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        arrowUI.localRotation = Quaternion.Euler(0, 0, angle - 90f);

        // Clamp arrow to screen edge (CORNER-SAFE)
        float maxX = (canvasRect.sizeDelta.x * 0.5f) - edgeOffset;
        float maxY = (canvasRect.sizeDelta.y * 0.5f) - edgeOffset;

        Vector2 absDir = new Vector2(Mathf.Abs(dir.x), Mathf.Abs(dir.y));

        float scaleX = absDir.x > 0 ? maxX / absDir.x : float.MaxValue;
        float scaleY = absDir.y > 0 ? maxY / absDir.y : float.MaxValue;

        float scale = Mathf.Min(scaleX, scaleY);

        arrowUI.anchoredPosition = dir * scale;
    }
}
