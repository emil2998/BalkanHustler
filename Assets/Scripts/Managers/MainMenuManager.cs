using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button backToMainMenuFromOptionsButton;
    [SerializeField] private Button backToMainMenuFromCreditsButton;
    [SerializeField] private Toggle targetFramerateToggle;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject creditsPanel;

    private void OnEnable()
    {
        playButton.onClick.AddListener(OnPlayClicked);
        optionsButton.onClick.AddListener(OnOptionsClicked);
        exitButton.onClick.AddListener(OnExitClicked);
        backToMainMenuFromOptionsButton.onClick.AddListener(OnMainMenuClicked);
        backToMainMenuFromCreditsButton.onClick.AddListener(OnMainMenuClicked);
        targetFramerateToggle.onValueChanged.AddListener(OnFramerateToggleChanged);
        //reset active panels
        OnMainMenuClicked();

        SetAllButtonsInteractable(false);

        MobileFrameRateManager.ApplyFrameRate();
        targetFramerateToggle.isOn = MobileFrameRateManager.UseMaxRefreshRate;
    }

    private void OnDisable()
    {
        playButton.onClick.RemoveListener(OnPlayClicked);
        optionsButton.onClick.RemoveListener(OnOptionsClicked);
        exitButton.onClick.RemoveListener(OnExitClicked);
        backToMainMenuFromOptionsButton.onClick.RemoveListener(OnMainMenuClicked);
        backToMainMenuFromCreditsButton.onClick.RemoveListener(OnMainMenuClicked);
        targetFramerateToggle.onValueChanged.RemoveListener(OnFramerateToggleChanged);
    }

    private async void OnPlayClicked()
    {
        SetAllButtonsInteractable(false);
        if (Loader.Instance != null)
            await Loader.Instance.SwitchToGameplay();
    }
    private void OnOptionsClicked()
    {
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }
    private void OnMainMenuClicked()
    {
        mainMenuPanel.SetActive(true);
        optionsPanel.SetActive(false);
        creditsPanel.SetActive(false);
    }

    private void OnFramerateToggleChanged(bool useMax)
    {
        MobileFrameRateManager.UseMaxRefreshRate = useMax;
    }

    private void Update()
    {
        Debug.Log(Application.targetFrameRate);
    }

    private void OnExitClicked()
    {
        Application.Quit();
    }

    public void SetAllButtonsInteractable(bool value)
    {
        if (playButton != null) playButton.interactable = value;
        if (optionsButton != null) optionsButton.interactable = value;
        if (exitButton != null) exitButton.interactable = value;
    }
}
