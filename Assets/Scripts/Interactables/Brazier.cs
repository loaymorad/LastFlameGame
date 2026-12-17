using UnityEngine;

public class Brazier : MonoBehaviour, IInteractable
{
    public ParticleSystem fire;
    public Light fireLight;
    public Transform respawnPoint;
    public AudioClip lightClip;
    public float minRefill = 50f;

    public bool IsLit { get; private set; }
    public string Prompt => IsLit ? "" : "E   Light the brazier";

    void Start()
    {
        if (fire != null) fire.Stop();
        if (fireLight != null) fireLight.enabled = false;
    }

    public void Interact(GameObject player)
    {
        if (IsLit) return;
        IsLit = true;

        var flame = player.GetComponent<FlameSystem>();
        if (flame != null && flame.Energy < minRefill) flame.SetEnergy(minRefill);

        if (fire != null) fire.Play();
        if (fireLight != null) fireLight.enabled = true;
        if (AudioManager.I != null) AudioManager.I.PlaySFX(lightClip);

        Vector3 p = respawnPoint != null ? respawnPoint.position : transform.position + transform.forward * 1.5f;
        if (CheckpointManager.I != null) CheckpointManager.I.SetCheckpoint(p);
    }
}