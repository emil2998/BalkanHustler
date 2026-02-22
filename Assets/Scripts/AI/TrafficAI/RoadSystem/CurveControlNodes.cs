using UnityEngine;

public class CurveControlNodes : MonoBehaviour
{
    [SerializeField] public float gizmoSize = 0.4f;
    void OnDrawGizmos()
    {
        Gizmos.color = Color.lightPink;
        Gizmos.DrawSphere(transform.position, gizmoSize);
    }

}
