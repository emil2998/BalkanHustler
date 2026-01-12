using UnityEngine;
using UnityEngine.UI;

public class HungerThirstSystem : MonoBehaviour
{
    [Header("Sliders")]
    public Slider hungerSlider;
    public Slider thirstSlider;

    [Header("Icons")]
    public Image hungerIcon;
    public Image thirstIcon;

    [Header("Settings")]
    public float hungerDecayRate = 0.01f;   // per second (small values for slow decay)
    public float thirstDecayRate = 0.015f;  // per second
    public Color fullColor = new Color(0.3f, 0.8f, 0.3f); // green
    public Color emptyColor = new Color(0.8f, 0.1f, 0.1f); // red
    public float criticalThreshold = 0.2f; // 20%
    public float flashSpeed = 5f;

    void Update()
    {
        // Reduce values over time
        hungerSlider.value = Mathf.Clamp01(hungerSlider.value - hungerDecayRate * Time.deltaTime);
        thirstSlider.value = Mathf.Clamp01(thirstSlider.value - thirstDecayRate * Time.deltaTime);

        // Update UI
        UpdateSliderUI(hungerSlider, hungerIcon);
        UpdateSliderUI(thirstSlider, thirstIcon);
    }

    void UpdateSliderUI(Slider slider, Image icon)
    {
        // Smooth gradient from full -> empty
        icon.color = Color.Lerp(emptyColor, fullColor, slider.value);

        // Flashing if critical
        if (slider.value <= criticalThreshold)
        {
            float alpha = Mathf.Abs(Mathf.Sin(Time.time * flashSpeed));
            icon.color = new Color(icon.color.r, icon.color.g, icon.color.b, alpha);
        }
        else
        {
            icon.color = new Color(icon.color.r, icon.color.g, icon.color.b, 1f);
        }
    }

    // Restore methods
    public void RestoreHunger(float amount)
    {
        hungerSlider.value = Mathf.Clamp01(hungerSlider.value + amount);
    }

    public void RestoreThirst(float amount)
    {
        thirstSlider.value = Mathf.Clamp01(thirstSlider.value + amount);
    }

    // Get percentage for VitalsManager
    public float GetHungerPercentage() => hungerSlider.value;
    public float GetThirstPercentage() => thirstSlider.value;
}
