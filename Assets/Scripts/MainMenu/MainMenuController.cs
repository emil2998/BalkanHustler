using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private Button startButton;

    void Awake()
    {
        if (startButton != null)
            startButton.onClick.AddListener(OnStartButtonClicked);
    }

    void OnStartButtonClicked()
    {
        if (UIManager.Instance != null)
            UIManager.Instance.StartGame();
    }
}
