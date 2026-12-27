using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class MonsterTracker : MonoBehaviour
{
    [Header("Target & Range")]
    public Transform player;
    public string playerTag = "Player";
    public float detectionRange = 10f;
    public float stoppingDistance = 1.5f;
    public float loseTargetWaitTime = 2f;

    [Header("Roaming")]
    public Transform roamCenter;
    public float roamRadius = 50f;
    public float roamWaitTime = 1f;
    public float roamSpeed = 2.5f;
    public float minRoamDistance = 10f;

    [Header("Chasing")]
    public float chaseSpeed = 3f;

    [Header("Optional Animator")]
    public Animator animator;
    public string speedParameter = "Speed";

    private NavMeshAgent agent;
    private Vector3 originPoint;
    private float waitTimer;
    private float loseTargetTimer;
    private bool wasChasing;
    private bool hasRoamDestination;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = true;
        originPoint = roamCenter != null ? roamCenter.position : transform.position;

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindGameObjectWithTag(playerTag);
            if (foundPlayer != null)
            {
                player = foundPlayer.transform;
            }
        }

        PickNewRoamDestination();
    }

    private void Update()
    {
        if (agent == null || !agent.isOnNavMesh)
        {
            UpdateAnimatorSpeed(0f);
            return;
        }

        bool playerInRange = false;
        float distanceToPlayer = Mathf.Infinity;

        if (player != null)
        {
            distanceToPlayer = Vector3.Distance(transform.position, player.position);
            playerInRange = distanceToPlayer <= detectionRange;
        }

        if (playerInRange)
        {
            wasChasing = true;
            loseTargetTimer = 0f;
            ChasePlayer(distanceToPlayer);
        }
        else if (wasChasing)
        {
            agent.isStopped = true;
            loseTargetTimer += Time.deltaTime;

            if (loseTargetTimer >= loseTargetWaitTime)
            {
                wasChasing = false;
                loseTargetTimer = 0f;
                waitTimer = 0f;
                hasRoamDestination = false;
                agent.isStopped = false;
                Roam();
            }
        }
        else
        {
            Roam();
        }

        UpdateAnimatorSpeed(agent.velocity.magnitude);
    }

    private void ChasePlayer(float distanceToPlayer)
    {
        hasRoamDestination = false;
        waitTimer = 0f;
        agent.speed = chaseSpeed;
        agent.stoppingDistance = stoppingDistance;

        if (distanceToPlayer > stoppingDistance)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.isStopped = true;
        }
    }

    private void Roam()
    {
        agent.speed = roamSpeed;
        agent.stoppingDistance = 1.0f;
        agent.isStopped = false;

        if (!hasRoamDestination)
        {
            PickNewRoamDestination();
            return;
        }

        if (agent.pathPending) return;

        if (agent.remainingDistance <= agent.stoppingDistance)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= roamWaitTime)
            {
                waitTimer = 0f;
                PickNewRoamDestination();
            }
        }
    }

    private void PickNewRoamDestination()
    {
        Vector3 center = roamCenter != null ? roamCenter.position : originPoint;

        for (int i = 0; i < 20; i++)
        {
            Vector2 circle = Random.insideUnitCircle * roamRadius;
            Vector3 candidate = center + new Vector3(circle.x, 0f, circle.y);

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 5.0f, NavMesh.AllAreas))
            {
                if (Vector3.Distance(transform.position, hit.position) < minRoamDistance)
                    continue;

                NavMeshPath path = new NavMeshPath();
                if (agent.CalculatePath(hit.position, path) && path.status == NavMeshPathStatus.PathComplete)
                {
                    agent.SetDestination(hit.position);
                    hasRoamDestination = true;
                    return;
                }
            }
        }

        hasRoamDestination = false;
    }
    private void UpdateAnimatorSpeed(float speed)
    {
        if (animator != null && !string.IsNullOrEmpty(speedParameter))
        {
            animator.SetFloat(speedParameter, speed);
        }
    }
}