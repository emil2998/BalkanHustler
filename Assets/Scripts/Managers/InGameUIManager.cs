using UnityEngine;

public class InGameUIManager : MonoBehaviour
{
    [SerializeField] private GameObject mobileCanvas;
    private void Awake()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            mobileCanvas.SetActive(true);
        }
        else
        {
            mobileCanvas.SetActive(false);
        }
    }    
}
