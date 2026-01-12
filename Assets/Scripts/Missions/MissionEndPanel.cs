using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class MissionEndPanel : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private CanvasGroup panelCanvasGroup; // For fading
    [SerializeField] private TextMeshProUGUI messageText;

    [Header("Settings")]
    [SerializeField] private float displayTime = 2f;  // Time panel stays fully visible
    [SerializeField] private float fadeTime = 1f;     // Fade duration

    private Coroutine currentRoutine;

    private void Awake()
    {
        if (panelCanvasGroup == null)
            panelCanvasGroup = GetComponent<CanvasGroup>();

        panelCanvasGroup.alpha = 0f; // Start hidden
        panelCanvasGroup.interactable = false;
        panelCanvasGroup.blocksRaycasts = false;
    }

    /// <summary>
    /// Call this to show the panel with a message.
    /// </summary>
    public void ShowMissionEnd(string message)
    {
        if (messageText != null)
            messageText.text = message;

        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = StartCoroutine(ShowAndFadeRoutine());
    }

    private IEnumerator ShowAndFadeRoutine()
    {
        // Show panel immediately
        panelCanvasGroup.alpha = 1f;
        panelCanvasGroup.interactable = true;
        panelCanvasGroup.blocksRaycasts = true;

        // Wait for display time
        yield return new WaitForSeconds(displayTime);

        // Fade out
        float t = 0f;
        float startAlpha = panelCanvasGroup.alpha;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            panelCanvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t / fadeTime);
            yield return null;
        }

        panelCanvasGroup.alpha = 0f;
        panelCanvasGroup.interactable = false;
        panelCanvasGroup.blocksRaycasts = false;
        currentRoutine = null;
    }
}
