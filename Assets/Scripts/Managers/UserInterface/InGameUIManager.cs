using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class InGameUIManager : MonoBehaviour
{
    [SerializeField] private GameObject mobileCanvas;
    [SerializeField] private GameObject PC_Canvas;
    [SerializeField] private Image runButton;
    [SerializeField] private Image shootButton;
    [SerializeField] private Image settingsButton;

    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerShooting playerShooting;

    public Action OnMenuClicked;
    private void Awake()
    {

#if UNITY_EDITOR
        if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
        {
            mobileCanvas.SetActive(true);
            PC_Canvas.SetActive(false);
        }
        else
        {
            mobileCanvas.SetActive(false);
            PC_Canvas.SetActive(true);
        }

#else
        if (Application.platform == RuntimePlatform.Android)
        {
            mobileCanvas.SetActive(true);
            PC_Canvas.SetActive(false);
        }           
        else
        {
            mobileCanvas.SetActive(false);
            PC_Canvas.SetActive(true);
        }          
#endif
    }

    private void OnEnable()
    {
        playerMovement.OnRunningToogled += RunBtnToggle;
        playerShooting.OnShootingPressed += ShootBtnPressed;
        playerShooting.OnShootingReleased += ShootBtnReleased;
    }

    private void OnDisable()
    {
        playerMovement.OnRunningToogled -= RunBtnToggle;
        playerShooting.OnShootingPressed -= ShootBtnPressed;
        playerShooting.OnShootingReleased -= ShootBtnReleased;
    }

    private void ShootBtnPressed()
    {
        Color currentColor = shootButton.color;
        currentColor.a = 0.3f;
        shootButton.color = currentColor;
    }
    private void ShootBtnReleased()
    {
        Color currentColor = shootButton.color;
        currentColor.a = 1f;
        shootButton.color = currentColor;
    }
    private void RunBtnToggle()
    {
        Color currentColor = runButton.color;

        if (playerMovement.IsRunning)
        {      
            currentColor.a = 0.3f;
            
        }
        else
        {
            currentColor.a = 1f;
        }
        runButton.color = currentColor;
    }

    public async void OnPlayerBackToMenu()
    {

        Color currentColor = settingsButton.color;
        currentColor.a = 0.3f;
        currentColor.a = 1f;

        settingsButton.color = currentColor;

        if (Loader.Instance != null)
            await Loader.Instance.SwitchBackToMainMenu();
    }

}
