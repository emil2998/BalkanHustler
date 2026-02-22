using System.Collections;
using UnityEngine;

public class UIWantedPanel : MonoBehaviour
{
    [Header("Panel Reference")]
    [SerializeField] private GameObject panel;          // the panel to show/hide
    [SerializeField] private UIFlashPanel flashPanel;   // optional flash effect


    private bool lastWantedState = false; // tracks if wanted was active last frame

    void Start()
    {
        if (panel == null)
        {
            Debug.LogError("Panel not assigned!");
            return;
        }

        panel.SetActive(false); // start hidden
    }

    void Update()
    {
        if (WantedManager.Instance == null) return;

        bool isWanted = WantedManager.Instance.IsWanted();

        // Show panel when wanted becomes active
        if (isWanted && !lastWantedState)
        {
            panel.SetActive(true);

            // Flash effect
            if (flashPanel != null)
                flashPanel.Flash();
        }
        // Hide panel when wanted becomes inactive
        else if (!isWanted && lastWantedState)
        {
            panel.SetActive(false);
        }

        lastWantedState = isWanted;
    }
}
