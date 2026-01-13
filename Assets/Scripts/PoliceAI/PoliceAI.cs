using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PoliceAI : MonoBehaviour
{
    public NavMeshAgent agent;

    [Header("Detection")]
    public float hearRadius = 60f;          // notified radius from WantedManager
    public float spotRadius = 30f;          // visual detection radius
    [Range(0, 180)] public float fov = 120f; // field of view
    public LayerMask sightMask;             // layers that block sight (walls)
    public Transform player;

    [Header("Combat")]
    public float chaseSpeed = 6f;
    public float patrolSpeed = 3.5f;
    public float shootRange = 18f;
    public float shootInterval = 0.6f;

    [Header("Bullet Settings")]
    public GameObject bulletPrefab;         // your Bullet prefab
    public Transform muzzle;                // muzzle position
    public float fixedBulletHeight = 1.2f;  // optional: keep bullets at this height
    public int damagePerShot = 10;          // set bullet damage dynamically
    [SerializeField] private GameObject weaponRef;

    [Header("Search")]
    public float loseSightTime = 6f;        // how long to keep searching
    float lastSeenTime = -999f;

    public enum PoliceState { Patrol, MoveToCrime, Chase, Shooting, Search }
    PoliceState state = PoliceState.Patrol;

    float lastShotTime;
    Vector3 lastKnownPos;

    [SerializeField] private Animator animator;

    [Header("Node Patrol")]
    public PedestriansNode CurrentNode;
    private PedestriansNode nextNode;
    private PedestriansNode[] allNodes;

    Vector3 crimeTarget;

    bool hasReportedThisChase = false;

    public event Action<PoliceState> OnStateChanged;
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (player == null && GameObject.FindWithTag("Player"))
            player = GameObject.FindWithTag("Player").transform;

        agent.updateRotation = true;
    }

    void OnEnable()
    {
        weaponRef.SetActive(false);
        WantedManager.Instance.OnCrimeReported += OnCrimeReported;
        WantedManager.Instance.OnWantedCleared += StopChase;
    }
    void OnDisable()
    {
        if (WantedManager.Instance != null)
        {

            WantedManager.Instance.OnCrimeReported -= OnCrimeReported;
        WantedManager.Instance.OnWantedCleared -= StopChase;
        }
    }

    void FaceTarget(Vector3 target, float turnSpeed = 12f)
    {
        Vector3 dir = target - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.001f) return;

        Quaternion rot = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, rot, Time.deltaTime * turnSpeed);
    }

    void Update()
    {
        UpdateAnimations();


        if (state != PoliceState.Patrol && !WantedManager.Instance.IsWanted())
        {
            ReturnToPatrol();
        }


        switch (state)
        {
            case PoliceState.Patrol:
                OnStateChanged?.Invoke(state);
                PatrolTick();
                break;
            case PoliceState.MoveToCrime:
                OnStateChanged?.Invoke(state);
                MoveToCrimeTick();
                break;
            case PoliceState.Chase:
                OnStateChanged?.Invoke(state);
                ChaseTick();
                break;
            case PoliceState.Shooting:
                OnStateChanged?.Invoke(state);
                ShootingTick();
                break;
            case PoliceState.Search:
                OnStateChanged?.Invoke(state);
                SearchTick();
                break;
        }


    }

    public void SetAllNodes(PedestriansNode[] nodes)
    {
        allNodes = nodes;
    }

    public void SetCurrentNode(PedestriansNode node)
    {
        CurrentNode = node;
    }

    void PatrolTick()
    {
        if (PlayerInSight() && WantedManager.Instance.IsWanted())
        {
            EnterChase();
            return;
        }

        if (CurrentNode == null || CurrentNode.connections.Count == 0)
        {
            // fallback to closest node
            CurrentNode = FindClosestNode();
            if (CurrentNode == null) return;
        }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            PickNextNode();
        }

    }



    void PickNextNode()
    {
        if (CurrentNode == null || CurrentNode.connections == null || CurrentNode.connections.Count == 0)
        {
            Destroy(gameObject);
            return;
        }

        nextNode = CurrentNode.connections[
            UnityEngine.Random.Range(0, CurrentNode.connections.Count)
        ];
        agent.speed = patrolSpeed;
        agent.isStopped = false;
        agent.SetDestination(nextNode.transform.position);

        CurrentNode = nextNode;
    }

    void ReturnToPatrol()
    {

        hasReportedThisChase = false;
        state = PoliceState.Patrol;
        agent.isStopped = false;
        agent.speed = patrolSpeed;

        if (CurrentNode == null)
        {
            CurrentNode = FindClosestNode();

        }

        if (CurrentNode != null)
        {

            agent.SetDestination(CurrentNode.transform.position);
        }

        if (agent.remainingDistance <= agent.stoppingDistance)
        {
            PickNextNode();
        }

    }

    PedestriansNode FindClosestNode()
    {
        if (allNodes == null || allNodes.Length == 0)
            return null;

        PedestriansNode closest = null;
        float minDist = float.MaxValue;

        foreach (var node in allNodes)
        {
            float d = (node.transform.position - transform.position).sqrMagnitude;
            if (d < minDist)
            {
                minDist = d;
                closest = node;
            }
        }
        return closest;
    }


    void MoveToCrimeTick()
    {
        if (PlayerInSight())
        {
            EnterChase();
            return;
        }


        if (!agent.hasPath)
        {
            agent.SetDestination(crimeTarget);
        }
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            // Arrived to investigate; if see player, handle in Update
            state = PoliceState.Search;
            lastSeenTime = Time.time;
        }
    }

    void EnterChase()
    {
        lastKnownPos = player.position;
        lastSeenTime = Time.time;

        if (!hasReportedThisChase)
        {
            WantedManager.Instance.ReportCrime(player.position);
            hasReportedThisChase = true;
        }

        state = PoliceState.Chase;
        agent.speed = chaseSpeed;
        agent.isStopped = false;
        agent.SetDestination(player.position);
    }

    void ChaseTick()
    {
        if (player == null)
        {
            state = PoliceState.Patrol;
            return;
        }

        WantedManager.Instance.ExtendWanted();

        // Always move toward player
        agent.SetDestination(player.position);


        float dist = Vector3.Distance(transform.position, player.position);

        // Switch to Shooting if in range & has LOS
        if (dist <= shootRange && PlayerHasLineOfSight())
        {
            state = PoliceState.Shooting;
            agent.isStopped = true;
            lastShotTime = Time.time; // fire immediately
        }
        else
        {
            // Keep chasing
            agent.isStopped = false;
        }

        // Update last known position
        lastKnownPos = player.position;

        // Lost sight logic only applies if police were already chasing normally
        if (Time.time - lastSeenTime > loseSightTime)
        {
            state = PoliceState.Search;
            agent.isStopped = false;
            agent.SetDestination(lastKnownPos);
            lastSeenTime = Time.time;
        }
    }



    void ShootingTick()
    {
        if (player == null)
        {
            state = PoliceState.Patrol;
            agent.isStopped = false;
            return;
        }

        WantedManager.Instance.ExtendWanted();

        FaceTarget(player.position, 18f);

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist > shootRange)
        {
            lastSeenTime = Time.time;
            agent.isStopped = false;
            state = PoliceState.Chase;
            return;
        }

        // Fire periodically
        if (Time.time - lastShotTime >= shootInterval)
        {
            Shoot();
            lastShotTime = Time.time;
        }
    }



    void SearchTick()
    {
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            if (Time.time - lastSeenTime > loseSightTime)
            {
                ReturnToPatrol();
            }
        }
    }


    void Shoot()
    {
        if (muzzle == null || player == null || bulletPrefab == null) return;

        // Spawn position
        Vector3 spawnPos = muzzle.position;
        spawnPos.y = fixedBulletHeight;

        // Direction to player
        Vector3 targetPos = player.position + Vector3.up * 1f;
        Vector3 dir = (targetPos - spawnPos).normalized;

        // Rotation facing direction
        Quaternion rot = Quaternion.LookRotation(dir);

        // Spawn bullet
        GameObject bulletObj = Instantiate(bulletPrefab, spawnPos, rot);

        // Set damage dynamically if needed
        Bullet bulletScript = bulletObj.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.SetDamage(damagePerShot); // we can add a setter in Bullet
            bulletScript.shooterType = "Police";
            AudioManager.Instance.PlaySound("Shoot", transform.position);
        }
    }



    bool PlayerInSight()
    {
        if (player == null) return false;
        float dist = Vector3.Distance(transform.position, player.position);
        if (dist > spotRadius) return false;

        Vector3 toPlayer = (player.position - transform.position).normalized;
        float angle = Vector3.Angle(transform.forward, toPlayer);
        if (angle > fov * 0.5f) return false;

        return PlayerHasLineOfSight();
    }

    bool PlayerHasLineOfSight()
    {
        Vector3 origin = transform.position + Vector3.up * 1.2f;
        Vector3 dir = (player.position + Vector3.up * 1f - origin);
        float dist = dir.magnitude;
        dir /= dist;
        if (Physics.Raycast(origin, dir, out RaycastHit hit, dist, sightMask))
        {
            // hit something blocking view
            return false;
        }
        return true;
    }
    public void OnAttacked()
    {
        if (player == null) return;

        // Report the crime immediately
        WantedManager.Instance.ReportCrime(transform.position);
        WantedManager.Instance.ExtendWanted();

        // Start chasing the player directly
        lastKnownPos = player.position;
        lastSeenTime = Time.time;
        state = PoliceState.Chase;
        agent.speed = chaseSpeed;
        agent.isStopped = false;  // start moving toward the player

        if (Vector3.Distance(transform.position, player.position) <= shootRange)
            FaceTarget(player.position, 20f);
    }


    void OnCrimeReported(Vector3 crimePosition)
    {

        if (crimePosition == Vector3.zero) return;
        // If crime is far away we ignore
        if (Vector3.Distance(transform.position, crimePosition) > hearRadius) return;

        // If currently pursuing player or in combat, ignore or keep fighting
        if (state == PoliceState.Shooting || state == PoliceState.Chase) return;

        // Move to crime
        state = PoliceState.MoveToCrime;
        agent.speed = chaseSpeed;
        crimeTarget = crimePosition;
        agent.SetDestination(crimeTarget);
    }

    // external call to notify police they were killed or removed
    public void NotifyKilled()
    {
        WantedManager.Instance.ReportPoliceKilled();
    }

    void StopChase()
    {
        hasReportedThisChase = false;
        agent.isStopped = false;
        agent.speed = patrolSpeed;

        state = PoliceState.Patrol;

        if (CurrentNode == null)
            CurrentNode = FindClosestNode();

        if (CurrentNode != null)
            agent.SetDestination(CurrentNode.transform.position);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, spotRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, shootRange);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, hearRadius);

        if (state == PoliceState.Search)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(lastKnownPos, 2f);
        }

    }


    #region Animations

    private void UpdateAnimations()
    {
        float speed = agent.velocity.sqrMagnitude;

        if (speed < 0.01f)
        {
            //idle
            weaponRef.SetActive(true);
            animator.SetInteger("WeaponType_int", 1);
            animator.SetFloat("Speed_f", 0f);
        }
        else if (state == PoliceState.Chase)
        {
            //run   
            weaponRef.SetActive(true);
            animator.SetInteger("WeaponType_int", 1);
            animator.SetFloat("Speed_f", 1f);
        }
        else if (state == PoliceState.Patrol)
        {
            //walk
            weaponRef.SetActive(false);
            animator.SetInteger("WeaponType_int", 0);
            animator.SetFloat("Speed_f", 0.4f);
        }
    }


    #endregion
}
