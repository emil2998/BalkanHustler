using UnityEngine;

public class CarBrakeLights : MonoBehaviour
{
    [SerializeField] private CarAI car;
    [SerializeField] private Renderer[] brakeLightRenderers;

    [Header("Emission")]
    [SerializeField] private Color brakeColor = Color.red;
    [SerializeField] private float emissionIntensity = 2f;

    MaterialPropertyBlock mpb;
    bool lightsOn;

    void Awake()
    {
        mpb = new MaterialPropertyBlock();
    }

    void LateUpdate()
    {
        bool shouldBeOn = car.IsBraking || car.CurrentSpeed < 0.2f;

        if (shouldBeOn == lightsOn)
            return;

        lightsOn = shouldBeOn;
        UpdateLights(lightsOn);
    }

    void UpdateLights(bool on)
    {
        foreach (var rend in brakeLightRenderers)
        {
            if (!rend) continue;

            rend.GetPropertyBlock(mpb);
            mpb.SetColor("_EmissionColor",
                on ? brakeColor * emissionIntensity : Color.black);
            rend.SetPropertyBlock(mpb);
        }
    }
}
