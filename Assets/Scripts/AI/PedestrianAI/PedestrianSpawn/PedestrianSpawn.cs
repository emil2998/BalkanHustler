using UnityEngine;

public class PedestrianSpawn : MonoBehaviour
{

    [SerializeField] private float gizmoSize = 0.5f;

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position, gizmoSize);
    }
#endif
}
