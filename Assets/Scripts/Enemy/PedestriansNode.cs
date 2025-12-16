using System.Collections.Generic;
using UnityEngine;

public class PedestriansNode : MonoBehaviour
{
    public List<PedestriansNode> connections = new();

    [Header("Node Type")]
    public bool isCrosswalk;
    public float waitTime = 2f;
    public float gizmoSize = 0.5f;

    void OnDrawGizmos()
    {
        Gizmos.color = isCrosswalk ? Color.yellow : Color.green;
        Gizmos.DrawSphere(transform.position, gizmoSize);

        Gizmos.color = Color.white;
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
                Vector3 arrowPos = start + (end - start) * 0.5f;

                // Direction along XZ plane
                Vector3 dir = (end - start).normalized;
                dir.y = 0;

                // Right and left for arrowhead
                float arrowAngle = 30f; // degrees
                float arrowLength = gizmoSize * 2f;

                Vector3 right = Quaternion.Euler(0, arrowAngle, 0) * -dir;
                Vector3 left = Quaternion.Euler(0, -arrowAngle, 0) * -dir;

                Gizmos.DrawLine(arrowPos, arrowPos + right * arrowLength);
                Gizmos.DrawLine(arrowPos, arrowPos + left * arrowLength);

            }

        }
    }
}
