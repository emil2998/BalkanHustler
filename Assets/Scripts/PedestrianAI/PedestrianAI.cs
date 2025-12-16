using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PedestrianAI : MonoBehaviour
{
    public PedestriansNode currentNode;

    private NavMeshAgent agent;
    private bool waiting = false;
    private bool firstNodeVisited = false;
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }
    void Start()
    {
        if (currentNode != null)
        {
            agent.SetDestination(currentNode.transform.position);
        }
    }

    void Update()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.2f)
        {
            ArriveAtNode();
        }

        // Rotate on XZ plane
        Vector3 velocity = agent.velocity;
        velocity.y = 0;

        if (velocity.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(velocity);
        }
    }
    System.Collections.IEnumerator WaitAtNode(float time)
    {
        yield return new WaitForSeconds(time);
        waiting = false;
        MoveToNextNode();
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
    void MoveToNextNode()
    {
        if (!firstNodeVisited)
        {
            // Mark first node as visited, then pick next
            firstNodeVisited = true;
        }

        if (currentNode.connections.Count == 0)
        {
            Destroy(gameObject);
            return;
        }
            

        PedestriansNode nextNode = currentNode.connections[
            Random.Range(0, currentNode.connections.Count)
        ];

        agent.SetDestination(nextNode.transform.position);
        currentNode = nextNode;
    }
}
