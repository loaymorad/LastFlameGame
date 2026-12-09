using System;
using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    public float radius = 1.2f;
    public static event Action<string> OnPromptChanged;   // Weaam's HUD shows this

    IInteractable current;
    string lastPrompt = "";

    void Update()
    {
        Vector3 center = transform.position + Vector3.up * 0.9f;
        Collider[] hits = Physics.OverlapSphere(center, radius, ~0, QueryTriggerInteraction.Collide);

        IInteractable best = null;
        float bestDist = float.MaxValue;
        foreach (var h in hits)
        {
            var it = h.GetComponentInParent<IInteractable>();
            if (it == null) continue;
            float d = (h.transform.position - center).sqrMagnitude;
            if (d < bestDist) { bestDist = d; best = it; }
        }
        current = best;

        string prompt = current != null ? current.Prompt : "";
        if (prompt != lastPrompt) { lastPrompt = prompt; OnPromptChanged?.Invoke(prompt); }

        if (current != null && Input.GetKeyDown(KeyCode.E)) current.Interact(gameObject);
    }
}
