using System.Collections.Generic;
using UnityEngine;


public enum TurnType
{
    Straight,
    Left,
    Right
}


[System.Serializable]
public class RoadConnection
{
    public RoadNode target;
    public float speedLimit = 4f;
    public bool curved;
    public TrafficLight trafficLight;
    public float stopCheckDistance = 0.2f; // normalized spline distance (0–1)
    public Transform[] controlPoints; // only used if curved
    public TurnType turnType;
}

public class RoadNode : MonoBehaviour
{
    public RoadConnection[] connections;
    public float gizmoSize = 0.4f;
    public float lastOccupiedTime;

    private readonly float[] ts = { 1f / 4f, 0.5f, 3f / 4f };

    void OnDrawGizmos()
    {
        // Draw node
        Gizmos.color = Color.deepPink;
        Gizmos.DrawSphere(transform.position, gizmoSize);

        if (connections == null) return;

        foreach (var c in connections)
        {
            if (c.target == null) continue;

            if (!c.curved || c.controlPoints == null || c.controlPoints.Length == 0)
            {
                Gizmos.color = Color.yellow;
                Vector3 a = transform.position;
                Vector3 b = c.target.transform.position;
                Gizmos.DrawLine(a, b);

                foreach (float t in ts)
                {
                    Vector3 p = Vector3.Lerp(a, b, t);
                    Vector3 dir = (b - a);
                    DrawArrow(p, dir);
                }
            }
            else
            {
                DrawSpline(c);
            }
        }
    }

    void DrawSpline(RoadConnection c)
    {
        Gizmos.color = Color.magenta;

        // Build point list: start -> controls -> end
        List<Vector3> points = new List<Vector3>();
        points.Add(transform.position);

        foreach (var cp in c.controlPoints)
        {
            if (cp != null)
                points.Add(cp.position);
        }

        points.Add(c.target.transform.position);

        Vector3 prev = points[0];

        const int resolution = 20;

        for (int i = 0; i < points.Count - 1; i++)
        {
            for (int j = 0; j <= resolution; j++)
            {
                float t = j / (float)resolution;
                Vector3 p = CatmullRom(
                    GetPoint(points, i - 1),
                    GetPoint(points, i),
                    GetPoint(points, i + 1),
                    GetPoint(points, i + 2),
                    t
                );

                Gizmos.DrawLine(prev, p);
                prev = p;
            }
        }

        foreach (float t in ts)
        {
            Vector3 p = SampleSpline(points, t);
            Vector3 next = SampleSpline(points, Mathf.Min(t + 0.02f, 1f));
            DrawArrow(p, next - p);
        }
    }

    Vector3 GetPoint(List<Vector3> pts, int index)
    {
        if (index < 0) return pts[0];
        if (index >= pts.Count) return pts[pts.Count - 1];
        return pts[index];
    }

    Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float t2 = t * t;
        float t3 = t2 * t;

        return 0.5f * (
            (2f * p1) +
            (-p0 + p2) * t +
            (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
            (-p0 + 3f * p1 - 3f * p2 + p3) * t3
        );
    }

    void DrawArrow(Vector3 pos, Vector3 dir, float size = 0.7f)
    {
        dir.Normalize();
        Vector3 right = Quaternion.LookRotation(dir) * Quaternion.Euler(0, 45, 0) * Vector3.forward;
        Vector3 left = Quaternion.LookRotation(dir) * Quaternion.Euler(0, -45, 0) * Vector3.forward;

        Gizmos.DrawLine(pos, pos + dir * size);
        Gizmos.DrawLine(pos + dir * size, pos + 0.6f * size * right);
        Gizmos.DrawLine(pos + dir * size, pos + 0.6f * size * left);
    }

    Vector3 SampleSpline(List<Vector3> pts, float t)
    {
        int count = pts.Count - 1;
        float scaledT = t * count;
        int i = Mathf.FloorToInt(scaledT);
        float localT = scaledT - i;

        return CatmullRom(
            GetPoint(pts, i - 1),
            GetPoint(pts, i),
            GetPoint(pts, i + 1),
            GetPoint(pts, i + 2),
            localT
        );
    }


}
