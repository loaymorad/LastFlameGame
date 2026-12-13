using UnityEngine;

public class ContactZone : MonoBehaviour
{
    WandererAI ai;
    void Awake() { ai = GetComponentInParent<WandererAI>(); }

    void OnTriggerStay(Collider other)
    {
        if (ai == null || ai.State != WandererState.Chasing) return;   // only an alerted Wanderer hurts
        var health = other.GetComponent<PlayerHealth>();
        if (health != null) health.RegisterContact();
    }
}
