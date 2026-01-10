using System.Collections.Generic;
using UnityEngine;

public class IntersectionTriggerController : MonoBehaviour
{
    public readonly HashSet<CarAI> carsInside = new();

    public void Enter(CarAI car)
    {
        carsInside.Add(car);
    }

    public void Exit(CarAI car)
    {
        carsInside.Remove(car);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        var col = GetComponent<Collider>();
        if (col)
            Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);
    }

}
