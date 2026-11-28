using UnityEngine;
using UnityEngine.AI;

public class KillerAI : MonoBehaviour
{
    public enum AIState
    {
        Patrol = 0,
        Chase = 2,
        Search = 3
    }

    public AIState currentState = AIState.Patrol;
    private NavMeshAgent agent;
    private Animator anim;

    [Header("Patrol Settings")]
    public Transform[] waypoints;
    private int currentWaypointIndex = -1;
    private const float ArrivalDistance = 1f;
    public float patrolSpeed = 1.5f;

    [Header("Vision Settings")]
    [Tooltip("Ignore View Radius while keeping View Angle and obstacle checks.")]
    [SerializeField] private bool unlimitedViewDistance;
    public float viewRadius = 15f;
    [Range(0, 360)]
    public float viewAngle = 90f;
    public Transform playerTarget;
    public LayerMask obstacleMask;
    public float chaseSpeed = 4.5f;

    [Header("Hearing Settings")]
    public float hearingRange = 12f;

    [Header("Search & Chase Settings")]
    public float loseSightDelay = 3f;
    [SerializeField, Min(0f)] private float searchDuration = 6f;
    private float loseSightTimer;
    private float searchTimeRemaining;

    [Header("Capture Settings")]
    [SerializeField] private float catchDistance = 1.2f;
    [SerializeField] private GameOverUI results;

    private void OnEnable()
    {
        PlayerController.NoiseGenerated += HearPlayerNoise;
    }

    private void OnDisable()
    {
        PlayerController.NoiseGenerated -= HearPlayerNoise;
    }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
    }

    private void Start()
    {
        if (agent != null && agent.isOnNavMesh)
            BeginPatrol();
    }

    private void Update()
    {
        if (!CanAct())
            return;

        UpdateBehavior();
        if (anim != null)
            anim.SetFloat("Speed", agent.velocity.magnitude);
    }

    private bool CanAct()
    {
        return agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh
            && !agent.isStopped && Time.timeScale > 0f;
    }

    private void UpdateBehavior()
    {
        if (CanSeePlayer())
        {
            if (currentState != AIState.Chase)
            {
                currentState = AIState.Chase;
                agent.speed = chaseSpeed;
            }

            loseSightTimer = 0f;
            if (!TryCatchPlayer())
                agent.SetDestination(playerTarget.position);
            return;
        }

        switch (currentState)
        {
            case AIState.Patrol:
                if (HasArrived())
                    SetRandomPatrolDestination();
                break;

            case AIState.Chase:
                loseSightTimer += Time.deltaTime;
                if (playerTarget == null || loseSightTimer >= loseSightDelay)
                    BeginPatrol();
                else
                    TryCatchPlayer();
                break;

            case AIState.Search:
                UpdateSearch();
                break;
        }
    }

    private void UpdateSearch()
    {
        if (agent.pathPending)
            return;

        if (agent.pathStatus == NavMeshPathStatus.PathInvalid && !HasArrived())
        {
            BeginPatrol();
            return;
        }

        if (!HasArrived())
            return;

        searchTimeRemaining -= Time.deltaTime;
        if (searchTimeRemaining <= 0f)
            BeginPatrol();
    }

    private bool HasArrived()
    {
        return !agent.pathPending && agent.remainingDistance <= Mathf.Max(ArrivalDistance, agent.stoppingDistance);
    }

    private void BeginPatrol()
    {
        currentState = AIState.Patrol;
        loseSightTimer = 0f;
        agent.speed = patrolSpeed;
        agent.ResetPath();
        SetRandomPatrolDestination();
    }

    private void SetRandomPatrolDestination()
    {
        if (waypoints == null || waypoints.Length == 0)
            return;

        bool excludeCurrent = waypoints.Length > 1 && currentWaypointIndex >= 0 && currentWaypointIndex < waypoints.Length;
        int randomIndex = Random.Range(0, waypoints.Length - (excludeCurrent ? 1 : 0));
        if (excludeCurrent && randomIndex >= currentWaypointIndex)
            randomIndex++;

        currentWaypointIndex = randomIndex;
        if (waypoints[currentWaypointIndex] != null)
            agent.SetDestination(waypoints[currentWaypointIndex].position);
    }

    private bool CanSeePlayer()
    {
        if (playerTarget == null)
            return false;

        Vector3 offset = playerTarget.position - transform.position;
        return (unlimitedViewDistance || offset.sqrMagnitude < viewRadius * viewRadius)
            && Vector3.Angle(transform.forward, offset) < viewAngle / 2f
            && HasClearLineToPlayer();
    }

    private bool HasClearLineToPlayer()
    {
        Vector3 eye = transform.position + Vector3.up * 1.5f;
        Vector3 target = playerTarget.position + Vector3.up;
        return !Physics.Linecast(eye, target, obstacleMask, QueryTriggerInteraction.Ignore);
    }

    private void HearPlayerNoise(Vector3 position, float radius)
    {
        if (playerTarget == null || !CanAct() || currentState == AIState.Chase)
            return;

        float audibleRange = Mathf.Min(hearingRange, radius);
        if (audibleRange <= 0f || (position - transform.position).sqrMagnitude > audibleRange * audibleRange)
            return;

        if (!NavMesh.SamplePosition(position, out NavMeshHit hit, 1f, agent.areaMask)
            || !agent.SetDestination(hit.position))
            return;

        currentState = AIState.Search;
        agent.speed = patrolSpeed;
        searchTimeRemaining = searchDuration;
    }

    private bool TryCatchPlayer()
    {
        if (results == null || playerTarget == null
            || (playerTarget.position - transform.position).sqrMagnitude > catchDistance * catchDistance
            || !HasClearLineToPlayer()
            || !playerTarget.TryGetComponent(out PlayerController player)
            || !player.isActiveAndEnabled)
            return false;

        agent.isStopped = true;
        player.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        results.ShowLose();
        return true;
    }
}
