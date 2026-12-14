using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(WandererAI))]
public class WandererAnimation : MonoBehaviour
{
    Animator anim;
    NavMeshAgent agent;
    WandererAI ai;

    void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();
        ai = GetComponent<WandererAI>();
    }

    void OnEnable() { ai.OnRepelled += HandleRepelled; }
    void OnDisable() { ai.OnRepelled -= HandleRepelled; }

    void HandleRepelled() { if (anim != null) anim.SetTrigger("Stagger"); }

    void Update()
    {
        if (anim == null) return;
        anim.SetFloat("Speed", agent.velocity.magnitude);
        anim.SetBool("Chasing", ai.State == WandererState.Chasing);
    }
}