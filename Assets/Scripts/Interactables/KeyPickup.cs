using UnityEngine;

public class KeyPickup : MonoBehaviour, IInteractable
{
    public AudioClip pickupClip;
    bool taken;

    public string Prompt => taken ? "" : "E   Take the key";

    public void Interact(GameObject player)
    {
        if (taken) return;
        var inv = player.GetComponent<PlayerInventory>();
        if (inv == null) return;
        taken = true;
        inv.AddKey();
        if (AudioManager.I != null) AudioManager.I.PlaySFX(pickupClip);
        gameObject.SetActive(false);
    }
}