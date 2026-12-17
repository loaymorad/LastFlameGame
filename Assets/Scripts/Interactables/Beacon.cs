using System.Collections;
using UnityEngine;

public class Beacon : MonoBehaviour, IInteractable
{
    public ParticleSystem[] ignitionFX;   
    public Light beaconLight;          
    public AudioClip igniteClip;
    public float winDelay = 3f;

    public bool IsIgnited { get; private set; }
    public string Prompt => IsIgnited ? "" : "E   Light the beacon";

    public void Interact(GameObject player)
    {
        var flame = player.GetComponent<FlameSystem>();
        if (IsIgnited || flame == null || flame.IsOut) return;   
        IsIgnited = true;

        flame.enabled = false;                                   
        var pc = player.GetComponent<PlayerController>();
        if (pc != null) pc.inputEnabled = false;

        foreach (var fx in ignitionFX) if (fx != null) fx.Play();
        if (beaconLight != null) beaconLight.enabled = true;
        if (AudioManager.I != null) AudioManager.I.PlaySFX(igniteClip);
        StartCoroutine(WinAfterDelay());
    }

    IEnumerator WinAfterDelay()
    {
        yield return new WaitForSeconds(winDelay);
        GameManager.I.SetState(GameState.Win);
    }
}