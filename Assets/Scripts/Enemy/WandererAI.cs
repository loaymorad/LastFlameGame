using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public enum WandererState { Patrolling, Chasing, Returning }

[RequireComponent(typeof(NavMeshAgent))]
public class WandererAI : MonoBehaviour
{
    [Header("References")]
    public WaypointPath path;
    public Transform player;
    public FlameSystem playerFlame;

    [Header("Speeds")]
    public float patrolSpeed = 2.5f;
    public float chaseSpeed = 4.2f;

    [Header("Give up rule")]
    public float giveUpExtraDistance = 3f;
    public float giveUpTime = 4f;

    [Header("Stage 2")]
    public WandererConfig config;
    public LayerMask obstacleMask;       // set to Obstacle in the Inspector
    public float eyeHeight = 1.4f;
    public float crouchMultiplier = 0.7f;
    public float health = 100f;
    public float repelDamage = 30f;
    public float respawnDelay = 20f;
    public float fleeDistance = 10f;

    public WandererState State { get; private set; } = WandererState.Patrolling;
    public event System.Action OnRepelled;

    NavMeshAgent agent;
    int wpIndex;
    float outOfRangeTimer;
    PlayerController playerCtrl;
    float ignoreUntil;
    bool dissolved;
    float maxHealth;
    Renderer[] renderers;
    float stuckTimer;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        renderers = GetComponentsInChildren<Renderer>();
        maxHealth = health;
        if (config != null)
        {
            patrolSpeed = config.patrolSpeed;
            chaseSpeed = config.chaseSpeed;
            crouchMultiplier = config.crouchMultiplier;
            giveUpExtraDistance = config.giveUpExtraDistance;
            giveUpTime = config.giveUpTime;
            repelDamage = config.repelDamage;
            respawnDelay = config.respawnDelay;
        }
    }

    void OnEnable() { PlayerHealth.OnRepel += HandleRepel; }
    void OnDisable() { PlayerHealth.OnRepel -= HandleRepel; }

    void Start()
    {
        if (player == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) { player = p.transform; playerFlame = p.GetComponent<FlameSystem>(); }
        }
        if (player != null) playerCtrl = player.GetComponent<PlayerController>();
        EnterPatrol();
    }

    public float NoticeRange
    {
        get
        {
            if (playerFlame == null) return 0f;
            float r = playerFlame.Radius;                       // notice = flame radius
            if (playerCtrl != null && playerCtrl.IsCrouching) r *= crouchMultiplier;   // -30% when crouching
            return r;
        }
    }

    bool HasLineOfSight()
    {
        Vector3 from = transform.position + Vector3.up * eyeHeight;
        Vector3 to = player.position + Vector3.up * 1.0f;
        return !Physics.Linecast(from, to, obstacleMask);
    }

    bool CanSeePlayer(float dist)
    {
        if (Time.time < ignoreUntil) return false;
        return dist <= NoticeRange && HasLineOfSight();
    }

    void Update()
    {
        if (player == null || dissolved) return;
        float dist = Vector3.Distance(transform.position, player.position);

        switch (State)
        {
            case WandererState.Patrolling: UpdatePatrol(dist); break;
            case WandererState.Chasing: UpdateChase(dist); break;
            case WandererState.Returning: UpdateReturning(dist); break;
        }
        CheckStuck();
    }

    void EnterPatrol()
    {
        State = WandererState.Patrolling;
        agent.speed = patrolSpeed;
        if (path != null && path.Count > 0) agent.SetDestination(path.Get(wpIndex).position);
    }

    void UpdatePatrol(float dist)
    {
        if (CanSeePlayer(dist)) { EnterChase(); return; }
        if (path == null || path.Count == 0) return;
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            wpIndex = (wpIndex + 1) % path.Count;
            agent.SetDestination(path.Get(wpIndex).position);
        }
    }

    void EnterChase()
    {
        State = WandererState.Chasing;
        agent.speed = chaseSpeed;
        outOfRangeTimer = 0f;
    }

    void UpdateChase(float dist)
    {
        agent.SetDestination(player.position);
        bool lost = dist > NoticeRange + giveUpExtraDistance || !HasLineOfSight();
        if (lost) outOfRangeTimer += Time.deltaTime;
        else outOfRangeTimer = 0f;
        if (outOfRangeTimer >= giveUpTime) EnterReturning();
    }

    public void EnterReturning()
    {
        State = WandererState.Returning;
        agent.speed = patrolSpeed;
        if (path != null && path.Count > 0) agent.SetDestination(path.Get(wpIndex).position);
    }

    void UpdateReturning(float dist)
    {
        if (CanSeePlayer(dist)) { EnterChase(); return; }
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.5f) EnterPatrol();
    }

    void HandleRepel(PlayerHealth p)
    {
        if (State != WandererState.Chasing || dissolved) return;
        health -= repelDamage;
        OnRepelled?.Invoke();
        ignoreUntil = Time.time + 4f;               // frightened, cannot notice for 4 s
        if (health <= 0f) { StartCoroutine(DissolveAndRespawn()); return; }

        EnterReturning();
        Vector3 away = (transform.position - player.position).normalized;
        if (NavMesh.SamplePosition(transform.position + away * fleeDistance, out var hit, 3f, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }

    public void ResetToPatrol()                      // Weaam calls this on respawn
    {
        ignoreUntil = Time.time + 3f;
        EnterReturning();
    }

    IEnumerator DissolveAndRespawn()
    {
        dissolved = true;
        agent.enabled = false;
        foreach (var r in renderers) r.enabled = false;
        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;

        yield return new WaitForSeconds(respawnDelay);

        Vector3 spawn = (path != null && path.Count > 0) ? path.Get(0).position : transform.position;
        transform.position = spawn;
        agent.enabled = true;
        agent.Warp(spawn);
        foreach (var r in renderers) r.enabled = true;
        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = true;
        health = maxHealth;
        wpIndex = 0;
        dissolved = false;
        EnterPatrol();
    }

    void CheckStuck()
    {
        if (!agent.enabled || !agent.isOnNavMesh) return;
        if (path == null || path.Count == 0) return;
        if (State == WandererState.Chasing) return;

        bool notMoving = agent.velocity.sqrMagnitude < 0.01f;
        bool farFromGoal = !agent.pathPending && agent.remainingDistance > agent.stoppingDistance + 0.5f;
        bool badPath = !agent.pathPending && agent.pathStatus != NavMeshPathStatus.PathComplete;

        if ((notMoving && farFromGoal) || badPath) stuckTimer += Time.deltaTime;
        else stuckTimer = 0f;

        if (stuckTimer > 2f)
        {
            stuckTimer = 0f;
            wpIndex = (wpIndex + 1) % path.Count;          // skip the unreachable waypoint
            agent.SetDestination(path.Get(wpIndex).position);
            Debug.LogWarning(name + " was stuck, skipped to waypoint " + wpIndex, this);
        }
    }
}
