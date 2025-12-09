using System;
using System.Threading.Tasks;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Loader : MonoBehaviour
{

    private string gameplay_Scene_Address = "Gameplay";
    private string mainMenu_UI_Scene_Address;
    private const string MAINMENU_UI_MOBILE_ADDRESS = "MainMenu_Mobile";
    private const string MAINMENU_UI_PC_ADDRESS = "MainMenu_PC";

    private AsyncOperationHandle<SceneInstance> mainMenuHandle;
    private AsyncOperationHandle<SceneInstance> gameplayHandle;

    [Header("Loading UI")]
    [SerializeField] private GameObject loadingPanel;  // Panel to fade in/out
    [SerializeField] private Slider progressSlider;
    [SerializeField] private TMP_Text progressText;    // Optional
    [SerializeField] private float minLoadingTime = 1.5f;      // Minimum loading screen time
    [SerializeField] private float progressSmoothSpeed = 3f;   // Speed of smooth fill
    [SerializeField] private float fadeDuration = 0.5f;        // Fade-in/out duration
    [SerializeField] private GameObject mainCanvasBackgroundImage;

    public static Loader Instance { get; private set; }

    private CanvasGroup panelCanvasGroup;

    private enum SceneState { None, Loading, Loaded, Unloading }
    private SceneState mainMenuState = SceneState.None;
    private SceneState gameplayState = SceneState.None;
    private bool isSwitchingScene = false;

    [SerializeField] private TMP_Text fpsCounter;
    float deltaTimeCounter = 0.0f;
    void Awake()
    {


        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);


#if UNITY_EDITOR
        if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
        {
            mainMenu_UI_Scene_Address = MAINMENU_UI_MOBILE_ADDRESS;
        }
        else
        {
            mainMenu_UI_Scene_Address = MAINMENU_UI_PC_ADDRESS;
        }

#else
        if (Application.platform == RuntimePlatform.Android)
        {
            mainMenu_UI_Scene_Address = MAINMENU_UI_MOBILE_ADDRESS;
        }           
        else
        {
            mainMenu_UI_Scene_Address = MAINMENU_UI_PC_ADDRESS;
        }          
#endif


        if (loadingPanel != null)
        {
            panelCanvasGroup = loadingPanel.GetComponent<CanvasGroup>();
            if (panelCanvasGroup == null)
                panelCanvasGroup = loadingPanel.AddComponent<CanvasGroup>();
            panelCanvasGroup.alpha = 0f;
            loadingPanel.SetActive(false);
        }
    }
    void Start() => _ = StartAsync();
    private async Task StartAsync()
    {
        await LoadSceneWithProgress(mainMenu_UI_Scene_Address, true);
    }

    public async Task SwitchToGameplay()
    {
        // Prevent switching if already switching OR main menu not fully loaded
        if (isSwitchingScene || mainMenuState != SceneState.Loaded) return;

        isSwitchingScene = true;
        try
        {
            if (mainMenuHandle.IsValid() && mainMenuState == SceneState.Loaded)
            {
                mainMenuState = SceneState.Unloading;
                loadingPanel.SetActive(true);
                await Addressables.UnloadSceneAsync(mainMenuHandle).Task;
                mainMenuHandle = default;
                mainMenuState = SceneState.None;
            }             
            await LoadSceneWithProgress(gameplay_Scene_Address, true);
        }
        catch (Exception e)
        {
            Debug.LogError("Scene switch failed: " + e);
        }
        finally
        {
            isSwitchingScene = false;
        }

    }

    public async Task SwitchBackToMainMenu()
    {
        // Prevent switching if already switching OR gameplay scene not fully loaded
        if (isSwitchingScene || gameplayState != SceneState.Loaded) return;

        isSwitchingScene = true;

        try
        {
            if (gameplayHandle.IsValid() && gameplayState == SceneState.Loaded)
            {
                gameplayState = SceneState.Unloading;
                loadingPanel.SetActive(true);
                await Addressables.UnloadSceneAsync(gameplayHandle).Task;
                gameplayHandle = default;
                gameplayState = SceneState.None;
            }              
            await LoadSceneWithProgress(mainMenu_UI_Scene_Address, true);
        }
        finally
        {
            isSwitchingScene = false;
        }
    }

    private async Task LoadSceneWithProgress(string sceneAddress, bool useProgressUI)
    {
        // Show loading panel
        if (useProgressUI && loadingPanel != null)
        {
            loadingPanel.SetActive(true);
            mainCanvasBackgroundImage.SetActive(true);
            panelCanvasGroup.alpha = 1f;
            progressSlider.value = 0f;
            if (progressText != null) progressText.text = "Loading... 0%";

    
        }

        await Task.Yield();
        // Start loading scene but do not activate
        var handle = Addressables.LoadSceneAsync(sceneAddress, LoadSceneMode.Additive, activateOnLoad: false);

        if (handle.Status == AsyncOperationStatus.Failed)
        {
            throw new Exception($"Addressables could not start loading scene '{sceneAddress}'");
        }

        float elapsedTime = 0f;
        float displayedProgress = 0f;

        while (!handle.IsDone || elapsedTime < minLoadingTime || displayedProgress < 0.989f)
        {
            elapsedTime += Time.deltaTime;

            if (useProgressUI)
            {
                 float targetProgress = Mathf.Min(elapsedTime / minLoadingTime, 0.99f);
                 displayedProgress = Mathf.Lerp(displayedProgress, targetProgress, Time.deltaTime * progressSmoothSpeed);

               

                if (progressSlider != null)
                {
                    progressSlider.value = displayedProgress;
                }
                if (progressText != null)
                {
                    progressText.text = $"Loading... {(int)(displayedProgress * 100)}%";
                }
            }

            await Task.Yield();

            if (handle.Status == AsyncOperationStatus.Failed)
            {
                throw new Exception($"Failed to load scene '{sceneAddress}'");
            }
        }

        Debug.Log("stavi loading na 100%");
        // Ensure full progress visually
        if (useProgressUI)
        {
            progressSlider.value = 1f;
            if (progressText != null)
            {
                progressText.text = "Loading... 100%";
            } 
        }
        var asyncOp = handle.Result.ActivateAsync();
        await WaitForAsyncOperation(asyncOp);
      
        await Task.Yield();
        // Fade out panel smoothly
        if (useProgressUI && loadingPanel != null)
        {
            await FadeOutPanel();
            loadingPanel.SetActive(false);
            if (sceneAddress != mainMenu_UI_Scene_Address)
            {
                mainCanvasBackgroundImage.SetActive(false);
            }
        }


        
        // Assign handle
        if (sceneAddress == mainMenu_UI_Scene_Address)
        {
            mainMenuHandle = handle;
            mainMenuState = SceneState.Loaded;

            var menuManager = FindFirstObjectByType<MainMenuManager>();
            if (menuManager != null)
                menuManager.SetAllButtonsInteractable(true);
        }
        else if (sceneAddress == gameplay_Scene_Address) 
        {
            gameplayHandle = handle;
            gameplayState = SceneState.Loaded;
        } 
    }


    private async Task FadeOutPanel()
    {
        if (panelCanvasGroup == null) return;

        float elapsed = 0f;
        float startAlpha = panelCanvasGroup.alpha;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            panelCanvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / fadeDuration);
            await Task.Yield();
        }

        panelCanvasGroup.alpha = 0f;
    }

    // Helper to await Unity AsyncOperation
    private Task WaitForAsyncOperation(AsyncOperation op)
    {
        var tcs = new TaskCompletionSource<bool>();
        op.completed += _ => tcs.SetResult(true);
        return tcs.Task;
    }

    private void Update()
    {
        deltaTimeCounter += (Time.unscaledDeltaTime - deltaTimeCounter) * 0.1f;
        ShowFPS();
    }
    private void ShowFPS()
    {
        float fps = 1.0f / deltaTimeCounter;
        fpsCounter.text = string.Format("{0:0.} FPS", fps);
    }
}
