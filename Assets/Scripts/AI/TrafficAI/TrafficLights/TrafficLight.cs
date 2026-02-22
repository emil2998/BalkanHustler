using UnityEngine;


public enum TrafficLightState
{
    Red,
    Yellow,
    Green
}

public class TrafficLight : MonoBehaviour
{
    [Header("Light Objects")]
    [SerializeField] private GameObject redLight;
    [SerializeField] private GameObject yellowLight;
    [SerializeField] private GameObject greenLight;

    public TrafficLightState State { get; private set; }

    // Used by CarAI
    public bool green => State == TrafficLightState.Green;

    void Awake()
    {
        SetState(TrafficLightState.Red);
    }

    public void SetState(TrafficLightState newState)
    {
        State = newState;

        if (redLight) redLight.SetActive(newState == TrafficLightState.Red);
        if (yellowLight) yellowLight.SetActive(newState == TrafficLightState.Yellow);
        if (greenLight) greenLight.SetActive(newState == TrafficLightState.Green);
    }
}
