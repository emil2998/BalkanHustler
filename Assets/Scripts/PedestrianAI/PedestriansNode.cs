using System.Collections.Generic;
using UnityEngine;

public class PedestriansNode : MonoBehaviour
{
    public List<PedestriansNode> connections = new();

    [Header("Node Type")]
    public bool isCrosswalk;
    public float waitTime = 2f;
    [SerializeField] private float gizmoSize = 0.5f;

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        Gizmos.color = isCrosswalk ? Color.yellow : Color.green;
        Gizmos.DrawSphere(transform.position, gizmoSize);

        Gizmos.color = Color.purple;
        foreach (var node in connections)
        {
            if (node != null)
            {
                if (node == null) continue;

                Vector3 start = transform.position;
                Vector3 end = node.transform.position;

                // Draw line
                Gizmos.DrawLine(start, end);

                // Arrow in middle
                Vector3 arrowPos1 = start + (end - start) * 0.5f;
                Vector3 arrowPos2 = start + (end - start) * 0.25f;
                Vector3 arrowPos3 = start + (end - start) * 0.75f;

                // Direction along XZ plane
                Vector3 dir = (end - start).normalized;
                dir.y = 0;

                // Right and left for arrowhead
                float arrowAngle = 30f; // degrees
                float arrowLength = gizmoSize * 2f;

                Vector3 right = Quaternion.Euler(0, arrowAngle, 0) * -dir;
                Vector3 left = Quaternion.Euler(0, -arrowAngle, 0) * -dir;

                Gizmos.DrawLine(arrowPos1, arrowPos1 + right * arrowLength);
                Gizmos.DrawLine(arrowPos1, arrowPos1 + left * arrowLength);

                Gizmos.DrawLine(arrowPos2, arrowPos2 + right * arrowLength);
                Gizmos.DrawLine(arrowPos2, arrowPos2 + left * arrowLength);

                Gizmos.DrawLine(arrowPos3, arrowPos3 + right * arrowLength);
                Gizmos.DrawLine(arrowPos3, arrowPos3 + left * arrowLength);

            }
        }
    }
#endif
}
