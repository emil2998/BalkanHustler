using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PedestrianAI : MonoBehaviour
{
    public PedestriansNode CurrentNode { get; private set; }
    public Transform PlayerAttacker { get; private set; }

    [SerializeField] private Animator animator;

    [Header("Movement")]
    [SerializeField] private float normalSpeed = 5f;
    [SerializeField] private float panicSpeed = 15f;
    [SerializeField] private float rotationSpeedMultiplier = 10f;
    [Tooltip("Used as percetange how much will each AI be faster or slower from default speed. Example: 0.1 value sets normal speed in range of 10% less or more from default normal speed.")]
    [SerializeField, Range(0.1f, 0.5f)] private float varianceSpeedMultiplier = 0.1f;
    [SerializeField] private float normalAcceleration = 8f;
    [SerializeField] private float panicAcceleration = 50f;
    [SerializeField] private float normalAngularSpeed = 120f;
    [SerializeField] private float panicAngularSpeed = 720f;


    private bool waiting = false;
    Coroutine waitCoroutine;

    [Header("Panic Settings")]
    [Tooltip("How far will flee target calculated be from AI")]
    [SerializeField] private float panicDistance = 15f;
    [Tooltip("Distance from player needed to exit panic mode")]
    [SerializeField] private float safeDistance = 20f;
    [Tooltip("Buffer added on top of safe distance so player does not affect it too much if on border movign in and out.")]
    [SerializeField] private float panicExitBuffer = 2f;

    [Tooltip("Minimum time between panics")]
    [SerializeField] private float panicCooldown = 2f;
    [SerializeField] private bool showRadiusGizmos = true;
    private float lastPanicTime = -999f;

    private NavMeshAgent agent;
    private Transform threat; // The player attacking, currently is set at start as Player, but should be passed what entity damaged it on attack and that should be threat so that we can have them run away from other AI
    private Vector3 currentFleeTarget;
    private PedestrianState state = PedestrianState.Normal;
    private PedestriansNode[] allNodes;

    public event Action<PedestrianState> OnStateChanged;

    private PedestriansNode nextNode;
    public enum PedestrianState
    {
        Normal,
        Panicking
    }

    #region Public Methods
    public void SetPlayer(Transform playerTransform)
    {
        PlayerAttacker = playerTransform;
    }

    public void SetCurrentNode(PedestriansNode currentNode)
    {
        CurrentNode = currentNode;
    }

    public void SetAllNodes(PedestriansNode[] nodes)
    {
        allNodes = nodes;
    }

    public void OnAttacked()
    {
        if (state == PedestrianState.Panicking)
            return;

        if (Time.time - lastPanicTime < panicCooldown)
            return;

        threat = PlayerAttacker;
        lastPanicTime = Time.time;
        EnterPanicState();
        //report to police that player attacked civilian
        WantedManager.Instance.ReportCrime(transform.position);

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
        normalSpeed *= UnityEngine.Random.Range((1-varianceSpeedMultiplier), (1+varianceSpeedMultiplier));
        panicSpeed *= UnityEngine.Random.Range((1 - varianceSpeedMultiplier), (1 + varianceSpeedMultiplier));
        agent.acceleration = normalAcceleration;
        agent.angularSpeed = normalAngularSpeed;
        agent.speed = normalSpeed;

        if (CurrentNode != null)
        {
            agent.SetDestination(CurrentNode.transform.position);
        }         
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
       // RotateTowardsVelocity();

        UpdateAnimations();

        if (waiting && agent.velocity.sqrMagnitude < 0.05f)
        {
            RotateTowardsNextNode();
        }
        else
        {
            RotateTowardsVelocity();
        }


    }

    void OnDrawGizmosSelected()
    {
        if (!showRadiusGizmos) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, safeDistance);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, panicDistance);
    }
    #endregion

    #region Movement
    void RotateTowardsVelocity()
    {
        Vector3 desiredVel = agent.desiredVelocity;
        desiredVel.y = 0;

        if (desiredVel.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(desiredVel), Time.deltaTime * rotationSpeedMultiplier);
        }
    }

    void HandleNormal()
    {
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            ArriveAtNode();
    }

    void ArriveAtNode()
    {
        if (waiting || state == PedestrianState.Panicking) return;

        //next node picked
        if (CurrentNode.connections.Count > 0)
        {
            nextNode = CurrentNode.connections[UnityEngine.Random.Range(0, CurrentNode.connections.Count)];
        }

        if (CurrentNode.isCrosswalk || CurrentNode.waitTime > 0)
        {
            agent.isStopped = true;
            agent.ResetPath();
            waiting = true;
            waitCoroutine = StartCoroutine(WaitAtNode(CurrentNode.waitTime));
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
        agent.isStopped = false;
        MoveToNextNode();
    }


    void MoveToNextNode()
    {
        if (CurrentNode.connections.Count == 0)
        {
            agent.isStopped = true;
            Destroy(gameObject);
            return;
        }

        //nextNode = CurrentNode.connections[UnityEngine.Random.Range(0, CurrentNode.connections.Count)];
        agent.velocity = Vector3.zero;
        agent.ResetPath();
        agent.isStopped = false;
        agent.SetDestination(nextNode.transform.position);
        CurrentNode = nextNode;
    }

    void RotateTowardsNextNode()
    {
        if (nextNode == null) return;

        Vector3 dir = nextNode.transform.position - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.01f) return;

        Quaternion targetRot = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRot,
            Time.deltaTime * rotationSpeedMultiplier
        );
    }


    PedestriansNode FindClosestNode()
    {
        if (allNodes == null || allNodes.Length == 0)
            return null;

        PedestriansNode closest = null;
        float minDistance = float.MaxValue;

        foreach (var node in allNodes)
        {
            float distance = (node.transform.position - transform.position).sqrMagnitude;
            if (distance < minDistance)
            {
                minDistance = distance;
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
        OnStateChanged?.Invoke(state);
        waiting = false;
        if(waitCoroutine != null)
        {
            StopCoroutine(waitCoroutine);
        }

        agent.velocity = Vector3.zero;
        agent.ResetPath();
        agent.acceleration = panicAcceleration;
        agent.angularSpeed = panicAngularSpeed;
        agent.speed = panicSpeed;

        // Calculate flee target once
        currentFleeTarget = CalculateFleeTarget();
        agent.SetDestination(currentFleeTarget);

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
        if (dist >= safeDistance + panicExitBuffer)
        {
            ExitPanicState();
        }
    }


    Vector3 CalculateFleeTarget()
    {
        // Move in the opposite direction of the threat, but only panicDistance away
        Vector3 fleeDir = (transform.position - threat.position).normalized;
        // Add small random variation
        float angle = UnityEngine.Random.Range(-30f, 30f);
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
        OnStateChanged?.Invoke(state);
        agent.acceleration = normalAcceleration;
        agent.angularSpeed = normalAngularSpeed;
        agent.speed = normalSpeed;
        threat = null;

        if (CurrentNode == null)
        {
            CurrentNode = FindClosestNode();
            if (CurrentNode == null) return;
        }

        if (CurrentNode != null)
            agent.SetDestination(CurrentNode.transform.position);
    }
    #endregion

    #region Animations

    private void UpdateAnimations()
    {
        float speed = agent.velocity.sqrMagnitude;

        if (speed < 0.01f)
        {
            //idle
            animator.SetFloat("Speed_f", 0f);
        }
        else if (state == PedestrianState.Panicking)
        {
            //run
            animator.SetFloat("Speed_f", 1f);     
        }
        else if (state == PedestrianState.Normal)
        {
            //walk
            animator.SetFloat("Speed_f", 0.4f);    
        }
    }


    #endregion
}
