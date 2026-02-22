using UnityEngine;

public class CrosswalkTrigger : MonoBehaviour
{
    public int pedestrians=0;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PedestrianAI"))
        {
            pedestrians++;

        }
            
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("PedestrianAI"))
        {
            pedestrians--;
        }
            
    }

    public bool HasPedestrians => pedestrians > 0;
}
