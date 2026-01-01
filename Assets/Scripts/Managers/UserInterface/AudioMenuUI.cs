using UnityEngine;
using UnityEngine.UI;

public class AudioMenuUI : MonoBehaviour
{
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;

    private void Start()
    {
        // Connect sliders dynamically to the AudioManager
        if (AudioManager.Instance != null)
        {
            if (masterVolumeSlider != null)
            {
                // Initialize value
                float value;
                AudioManager.Instance.masterMixer.GetFloat("MasterVolume", out value);
                masterVolumeSlider.value = Mathf.Pow(10f, value / 20f);

                // Add listener
                masterVolumeSlider.onValueChanged.AddListener(AudioManager.Instance.SetMasterVolume);
            }

            if (musicVolumeSlider != null)
            {
                // Initialize value
                float value;
                AudioManager.Instance.masterMixer.GetFloat("MusicVolume", out value);
                musicVolumeSlider.value = Mathf.Pow(10f, value / 20f);

                // Add listener
                musicVolumeSlider.onValueChanged.AddListener(AudioManager.Instance.SetMusicVolume);
            }
        }
    }
}
