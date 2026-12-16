using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CrackleAudio : MonoBehaviour
{
    public FlameSystem flame;
    public float minVolume = 0.05f, maxVolume = 0.8f;
    public float minPitch = 0.8f, maxPitch = 1.1f;

    AudioSource src;

    void Awake()
    {
        src = GetComponent<AudioSource>();
        if (flame == null) flame = GetComponentInParent<FlameSystem>();
    }

    void Update()
    {
        float t = flame.Energy / 100f;
        src.volume = Mathf.Lerp(minVolume, maxVolume, t);
        src.pitch = Mathf.Lerp(minPitch, maxPitch, t);
    }
}