using System.Collections;
using UnityEngine;

public class UIFlashPanel : MonoBehaviour
{
    [Header("Flash Settings")]
    [SerializeField] private float flashInterval = 0.15f;
    [SerializeField] private int flashCount = 6;

    Coroutine flashRoutine;

    private CanvasGroup canvasGroup;

    void Awake()
    {
        canvasGroup = gameObject.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void Flash()
    {
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        for (int i = 0; i < flashCount; i++)
        {
            canvasGroup.alpha = (canvasGroup.alpha > 0.5f) ? 0f : 1f;
            yield return new WaitForSeconds(flashInterval);
        }

        canvasGroup.alpha = 1f; // ensure fully visible at the end
        flashRoutine = null;
    }
}
