using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarAI : MonoBehaviour
{
    public RoadNode currentNode;
    public float maxSpeed = 4f;
    public float rotationSpeed = 8f;
    private float currentSpeed;
    public float brakeDistance = 2f;   // distance at which to start slowing
    public bool IsBraking { get; private set; }

    Rigidbody rb;

    RoadConnection currentConnection;
    float t;

    List<Vector3> splinePoints = new();
    public float CurrentSpeed => currentSpeed;


    [Header("Sensors")]
    public float sensorLength = 2.5f;
    public LayerMask obstacleMask;
    public float widthBetweenRays = 1.5f;              // left/right ray spread
    public float heightOffset = 1.5f;              // ray height offset
    public float forwardOffset = 3f;      // how far in front of car the rays start

    private bool passedTrafficLight;
    private bool isInsideCrosswalk = false;

    private IntersectionTriggerController currentIntersection;

    [Header("Failsafe")]
    public float stuckTimeLimit = 15f;      // seconds before despawn
    public float minMoveDistance = 0.05f;   // meters to count as movement

    private Vector3 lastPosition;
    private float stuckTimer;


    void Start()
    {
        currentSpeed = maxSpeed;

        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;

        lastPosition = transform.position;
        stuckTimer = 0f;

        ChooseNextConnection();
    }

    void FixedUpdate()
    {
        if (currentConnection == null) return;

        bool shouldStop = false;
        float targetSpeed;
        if (maxSpeed <= currentConnection.speedLimit)
        {
            targetSpeed = maxSpeed;
        }
        else
        {
            targetSpeed = currentConnection.speedLimit;
        }
        //traffic light check
        if (currentConnection.trafficLight && !currentConnection.trafficLight.green && !passedTrafficLight)
        {
            shouldStop = true;
        }

        //check for pedestrians on crosswalk
        if (CrosswalkAhead() && !isInsideCrosswalk)
        {
            shouldStop = true;
        }


        //obstacle ahead
        if (ObstacleAhead())
        {
            shouldStop = true;
        }

        //check for priority if other cars in intersection
        if (HasPriorityConflict())
        {
            shouldStop = true;
        }


        float prevSpeed = currentSpeed;
        // Smooth braking
        if (shouldStop)
        {

            currentSpeed = Mathf.Lerp(currentSpeed, 0f, 0.1f);
        }
        else
        {

            currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, 0.05f);
        }
        IsBraking = currentSpeed < prevSpeed - 0.01f;

        t += Time.fixedDeltaTime * currentSpeed / GetCurrentLength();
        t = Mathf.Clamp01(t);

        //check if already passed traffic light
        if (!passedTrafficLight && t >= currentConnection.stopCheckDistance)
        {
            passedTrafficLight = true;
        }


        Vector3 pos = GetPositionOnConnection(t);
        Vector3 nextPos = GetPositionOnConnection(Mathf.Min(t + 0.02f, 1f));

        rb.MovePosition(pos);

        Vector3 dir = (nextPos - pos);
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f)
        {
            Quaternion rot = Quaternion.LookRotation(dir.normalized, Vector3.up);
            rb.MoveRotation(
        Quaternion.Slerp(transform.rotation, rot, rotationSpeed * Time.fixedDeltaTime)
    );

        }

        if (t >= 1f)
        {
            currentNode.lastOccupiedTime = Time.time;
            currentNode = currentConnection.target;
            ChooseNextConnection();
        }

        CheckIfStuck();
    }

    void OnDestroy()
    {
        // If car is inside an intersection, remove it
        if (currentIntersection != null)
        {
            currentIntersection.Exit(this);
            currentIntersection = null;
        }
    }


    void CheckIfStuck()
    {
        float moved = Vector3.Distance(transform.position, lastPosition);

        if (moved < minMoveDistance)
        {
            stuckTimer += Time.fixedDeltaTime;

            if (stuckTimer >= stuckTimeLimit && passedTrafficLight && ObstacleAhead())
            {
                Despawn();
            }
        }
        else
        {
            stuckTimer = 0f;
            lastPosition = transform.position;
        }

        void Despawn()
        {
            // Optional: debug
            Debug.LogWarning($"Despawning stuck car: {name}");

            Destroy(gameObject);
        }

    }

    bool ObstacleAhead()
    {
        Vector3 origin = transform.position + Vector3.up * heightOffset + transform.forward * forwardOffset;
        Vector3[] offsets = { Vector3.zero, Vector3.right * widthBetweenRays, Vector3.left * widthBetweenRays };

        foreach (var offset in offsets)
        {
            Vector3 rayOrigin = origin + transform.TransformDirection(offset);
            if (Physics.Raycast(rayOrigin, transform.forward, out RaycastHit hit, sensorLength, obstacleMask))
            {
                // Optional: ignore very small hits like the road
                if (hit.collider.gameObject != gameObject)
                    return true;
            }
        }

        return false;
    }

    bool CrosswalkAhead()
    {
        Vector3 origin = transform.position + Vector3.up * heightOffset + transform.forward * forwardOffset;
        Vector3[] offsets = { Vector3.zero, Vector3.right * widthBetweenRays, Vector3.left * widthBetweenRays };

        foreach (var offset in offsets)
        {
            Vector3 rayOrigin = origin + transform.TransformDirection(offset);
            if (Physics.Raycast(rayOrigin, transform.forward, out RaycastHit hit, sensorLength))
            {
                if (hit.collider.gameObject.TryGetComponent(out CrosswalkTrigger cw))
                {
                    if (cw.HasPedestrians)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }


    void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        Gizmos.color = Color.red;
        Vector3 origin = transform.position + Vector3.up * heightOffset + transform.forward * forwardOffset;
        Vector3[] offsets = { Vector3.zero, Vector3.right * widthBetweenRays, Vector3.left * widthBetweenRays };

        foreach (var offset in offsets)
        {
            Vector3 rayOrigin = origin + transform.TransformDirection(offset);
            Gizmos.DrawLine(rayOrigin, rayOrigin + transform.forward * sensorLength);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out CrosswalkTrigger cw))
        {
            isInsideCrosswalk = true;
        }

        if (other.TryGetComponent(out IntersectionTriggerController intersection))
        {
            currentIntersection = intersection;
            intersection.Enter(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent(out CrosswalkTrigger cw))
        {
            isInsideCrosswalk = false;
        }

        if (other.TryGetComponent(out IntersectionTriggerController intersection))
        {
            intersection.Exit(this);
            if (currentIntersection == intersection)
                currentIntersection = null;
        }
    }

    bool HasPriorityConflict()
    {
        if (currentIntersection == null) return false;

        foreach (var other in currentIntersection.carsInside)
        {
            if (other == this) continue;
            if (other.currentConnection == null) continue;

            // LEFT yields to STRAIGHT
            if (currentConnection.turnType == TurnType.Left &&
                other.currentConnection.turnType == TurnType.Straight)
                return true;
        }

        return false;
    }

    #region Movement
    void ChooseNextConnection()
    {
        if (currentNode.connections.Length == 0)
        {
            currentConnection = null;
            return;
        }

        currentConnection = currentNode.connections[
            Random.Range(0, currentNode.connections.Length)
        ];

        BuildSplinePoints();
        t = 0f;
        passedTrafficLight = false;
    }

    // ---------------- SPLINE LOGIC ----------------

    void BuildSplinePoints()
    {
        splinePoints.Clear();
        splinePoints.Add(currentNode.transform.position);

        if (currentConnection.curved)
        {
            foreach (var cp in currentConnection.controlPoints)
                if (cp) splinePoints.Add(cp.position);
        }

        splinePoints.Add(currentConnection.target.transform.position);
    }

    Vector3 GetPositionOnConnection(float t)
    {
        if (!currentConnection.curved || splinePoints.Count < 3)
        {
            return Vector3.Lerp(
                currentNode.transform.position,
                currentConnection.target.transform.position,
                t
            );
        }

        return CatmullRomSpline(splinePoints, t);
    }

    Vector3 CatmullRomSpline(List<Vector3> pts, float t)
    {
        int count = pts.Count - 1;
        float scaledT = t * count;
        int i = Mathf.FloorToInt(scaledT);
        float localT = scaledT - i;

        Vector3 p0 = pts[Mathf.Clamp(i - 1, 0, count)];
        Vector3 p1 = pts[Mathf.Clamp(i, 0, count)];
        Vector3 p2 = pts[Mathf.Clamp(i + 1, 0, count)];
        Vector3 p3 = pts[Mathf.Clamp(i + 2, 0, count)];

        return 0.5f * (
            (2f * p1) +
            (-p0 + p2) * localT +
            (2f * p0 - 5f * p1 + 4f * p2 - p3) * localT * localT +
            (-p0 + 3f * p1 - 3f * p2 + p3) * localT * localT * localT
        );
    }

    float GetCurrentLength()
    {
        if (!currentConnection.curved)
            return Vector3.Distance(
                currentNode.transform.position,
                currentConnection.target.transform.position
            );

        float len = 0f;
        for (int i = 0; i < splinePoints.Count - 1; i++)
            len += Vector3.Distance(splinePoints[i], splinePoints[i + 1]);

        return len;
    }
    #endregion
}

