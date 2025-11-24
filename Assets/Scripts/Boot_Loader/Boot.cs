using UnityEngine;
using UnityEngine.AddressableAssets;

public class Boot : MonoBehaviour
{
    async void Start()
    {
        try
        {
            // Initialize Addressables
            var initHandle = Addressables.InitializeAsync();
        await initHandle.Task;
       
        // Load Loader scene
        var loadHandle = Addressables.LoadSceneAsync("Loader");
        await loadHandle.Task;
        }
        catch (System.Exception e)
    {
            Debug.LogError($"Boot initialization failed: {e}");
        }
    }
}
