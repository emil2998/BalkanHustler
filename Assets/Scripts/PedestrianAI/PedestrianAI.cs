using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PedestrianAI : MonoBehaviour
{
    [Header("Nodes")]
    public PedestriansNode currentNode;

    [Header("Movement")]
    private NavMeshAgent agent;
    private bool waiting = false;
    public float normalSpeed = 2f;
    public float panicSpeed = 5.5f;

    [Header("Panic Settings")]
    public float panicDistance = 15f;       // How far to flee
    public float safeDistance = 20f;        // Distance from player to exit panic
    public float repathInterval = 0.5f;     // How often to recalc flee path
    public float panicCooldown = 2f;        // Minimum time between panics
    public float panicCheckInterval = 0.3f; // How often to check safe distance
    public int fleeSamples = 8;             // Number of random directions to try for escaping obstacles

    private float lastPanicTime = -999f;
    private float repathTimer = 0f;
    private float panicCheckTimer = 0f;

    [Header("Threat")]
    private Transform threat; // The player attacking
    private Vector3 currentFleeTarget;
    public Transform playerAttacker;

    private PedestrianState state = PedestrianState.Normal;

    public enum PedestrianState
    {
        Normal,
        Panicking
    }

    #region Public Methods
    public void SetPlayer(Transform playerTransform)
    {
        playerAttacker = playerTransform;
    }

    public void OnAttacked()
    {
        if (state == PedestrianState.Panicking)
            return;

        if (Time.time - lastPanicTime < panicCooldown)
            return;

        threat = playerAttacker;
        lastPanicTime = Time.time;
        EnterPanicState();
    }
    #endregion

    #region Unity Methods
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }

    void Start()
    {
        normalSpeed *= Random.Range(0.9f, 1.1f);
        panicSpeed *= Random.Range(0.9f, 1.1f);

        agent.speed = normalSpeed;

        if (currentNode != null)
            agent.SetDestination(currentNode.transform.position);
    }

    void Update()
    {
        switch (state)
        {
            case PedestrianState.Normal:
                HandleNormal();
                break;
            case PedestrianState.Panicking:
                HandlePanic();
                break;
        }

        RotateTowardsVelocity();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, safeDistance);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, panicDistance);
    }
    #endregion

    #region Movement
    void RotateTowardsVelocity()
    {
        Vector3 vel = agent.velocity;
        vel.y = 0;

        if (vel.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(vel), Time.deltaTime * 10f);
    }

    void HandleNormal()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.2f)
            ArriveAtNode();
    }

    void ArriveAtNode()
    {
        if (waiting) return;

        if (currentNode.isCrosswalk || currentNode.waitTime > 0)
        {
            waiting = true;
            StartCoroutine(WaitAtNode(currentNode.waitTime));
        }
        else
        {
            MoveToNextNode();
        }
    }

    System.Collections.IEnumerator WaitAtNode(float time)
    {
        yield return new WaitForSeconds(time);
        waiting = false;
        MoveToNextNode();
    }

    void MoveToNextNode()
    {
        if (currentNode.connections.Count == 0)
        {
            Destroy(gameObject);
            return;
        }

        PedestriansNode nextNode = currentNode.connections[Random.Range(0, currentNode.connections.Count)];
        agent.SetDestination(nextNode.transform.position);
        currentNode = nextNode;
    }

    PedestriansNode FindClosestNode()
    {
        PedestriansNode[] nodes = FindObjectsByType<PedestriansNode>(FindObjectsSortMode.None);
        PedestriansNode closest = null;
        float minDist = Mathf.Infinity;

        foreach (var node in nodes)
        {
            float d = Vector3.Distance(transform.position, node.transform.position);
            if (d < minDist)
            {
                minDist = d;
                closest = node;
            }
        }
        return closest;
    }
    #endregion

    #region Panic
    void EnterPanicState()
    {
        state = PedestrianState.Panicking;
        waiting = false;
        StopAllCoroutines();

        agent.ResetPath();
        agent.speed = panicSpeed;

        // Calculate flee target once
        currentFleeTarget = CalculateFleeTarget();
        agent.SetDestination(currentFleeTarget);

        repathTimer = 0f;
        panicCheckTimer = 0f;
    }

    void HandlePanic()
    {
        if (threat == null)
        {
            ExitPanicState();
            return;
        }

        // Only recalc if agent has no path or is stuck
        if (!agent.hasPath || agent.remainingDistance < 0.5f)
        {
            currentFleeTarget = CalculateFleeTarget();
            agent.SetDestination(currentFleeTarget);
        }

        // Stop panicking if far enough
        float dist = Vector3.Distance(transform.position, threat.position);
        if (dist >= safeDistance)
        {
            ExitPanicState();
        }
    }


    Vector3 CalculateFleeTarget()
    {
        // Move in the opposite direction of the threat, but only panicDistance away
        Vector3 fleeDir = (transform.position - threat.position).normalized;
        // Add small random variation
        float angle = Random.Range(-30f, 30f);
        fleeDir = Quaternion.Euler(0, angle, 0) * fleeDir;

        Vector3 candidate = transform.position + fleeDir * panicDistance;

        // Make sure candidate is on NavMesh
        if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, panicDistance, NavMesh.AllAreas))
        {
            return hit.position;
        }

        // Fallback: just step back a bit
        return transform.position - fleeDir * (panicDistance * 0.5f);
    }


    void ExitPanicState()
    {
        state = PedestrianState.Normal;
        agent.speed = normalSpeed;
        threat = null;

        if (currentNode == null)
        {
            currentNode = FindClosestNode();
            if (currentNode == null) return;
        }

        if (currentNode != null)
            agent.SetDestination(currentNode.transform.position);
    }
    #endregion
}
