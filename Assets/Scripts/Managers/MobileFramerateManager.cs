using UnityEngine;

public static class MobileFrameRateManager
{
    private const string PREF_KEY = "UseMaxRefreshRate";

    public static bool UseMaxRefreshRate
    {
        get => PlayerPrefs.GetInt(PREF_KEY, 0) == 1;
        set
        {
            PlayerPrefs.SetInt(PREF_KEY, value ? 1 : 0);
            PlayerPrefs.Save();
            ApplyFrameRate();
        }
    }

    public static void ApplyFrameRate()
    {
        if (UseMaxRefreshRate)
        {
            var ratio = Screen.currentResolution.refreshRateRatio;

            // Convert ratio to integer Hz (e.g., numerator=120, denominator=1 - 120 Hz)
            int hz = Mathf.RoundToInt((float)ratio.numerator / ratio.denominator);

            Application.targetFrameRate = hz;
        }
        else
        {
            Application.targetFrameRate = 30;
        }
    }
}