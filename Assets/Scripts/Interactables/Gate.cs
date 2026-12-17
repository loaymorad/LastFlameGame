using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Gate : MonoBehaviour, IInteractable
{
    public int requiredKeys = 1;
    public int requiredBraziers = 0;      
    public Transform door;
    public float sinkDistance = 3.2f;
    public float openTime = 1.5f;
    public AudioClip openClip, lockedClip;

    public bool IsOpen { get; private set; }
    public string Prompt => IsOpen ? "" : (requiredBraziers > 0 ? "E   Open gate (keys + braziers)" : "E   Open gate");

    public void Interact(GameObject player)
    {
        if (IsOpen) return;
        var inv = player.GetComponent<PlayerInventory>();

        int lit = 0;
        foreach (var b in FindObjectsByType<Brazier>(FindObjectsSortMode.None)) if (b.IsLit) lit++;

        if (lit < requiredBraziers || inv == null || !inv.TrySpend(requiredKeys))
        {
            if (AudioManager.I != null) AudioManager.I.PlaySFX(lockedClip);
            return;
        }
        StartCoroutine(Open());
    }

    IEnumerator Open()
    {
        IsOpen = true;
        if (AudioManager.I != null) AudioManager.I.PlaySFX(openClip);
        var obstacle = door.GetComponent<NavMeshObstacle>();
        if (obstacle != null) obstacle.enabled = false;

        Vector3 start = door.position;
        Vector3 end = start + Vector3.down * sinkDistance;
        for (float t = 0f; t < openTime; t += Time.deltaTime)
        {
            door.position = Vector3.Lerp(start, end, t / openTime);
            yield return null;
        }
        door.position = end;
        foreach (var c in door.GetComponentsInChildren<Collider>()) c.enabled = false;
    }
}