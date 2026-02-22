using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class IntersectionTrafficController : MonoBehaviour
{
    [Header("Light Groups")]
    public TrafficLight[] groupA;
    public TrafficLight[] groupB;

    [Header("Timings")]
    public float greenTime = 6f;
    public float yellowTime = 2f;
    public float allRedTime = 1f;


    void Start()
    {
        StartCoroutine(TrafficLoop());
    }

    IEnumerator TrafficLoop()
    {
        while (true)
        {
            SetGroup(groupA, TrafficLightState.Green);
            SetGroup(groupB, TrafficLightState.Red);
            yield return new WaitForSeconds(greenTime);

            SetGroup(groupA, TrafficLightState.Yellow);
            yield return new WaitForSeconds(yellowTime);

            SetGroup(groupA, TrafficLightState.Red);
            yield return new WaitForSeconds(allRedTime);

            SetGroup(groupB, TrafficLightState.Green);
            yield return new WaitForSeconds(greenTime);

            SetGroup(groupB, TrafficLightState.Yellow);
            yield return new WaitForSeconds(yellowTime);

            SetGroup(groupB, TrafficLightState.Red);
            yield return new WaitForSeconds(allRedTime);
        }
    }

    void SetGroup(TrafficLight[] group, TrafficLightState state)
    {
        foreach (var light in group)
            if (light) light.SetState(state);
    }
}
