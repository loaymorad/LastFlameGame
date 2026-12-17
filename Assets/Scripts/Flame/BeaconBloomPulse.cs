using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class BeaconBloomPulse : MonoBehaviour
{
    public Volume volume;
    public Beacon beacon;
    public float peakIntensity = 4f;
    public float rampTime = 1.5f;

    Bloom bloom;
    float baseIntensity;
    float t;

    void Start()
    {
        if (volume == null) volume = GetComponent<Volume>();
        if (beacon == null) beacon = FindFirstObjectByType<Beacon>();
        if (volume != null && volume.profile.TryGet(out bloom)) baseIntensity = bloom.intensity.value;
    }

    void Update()
    {
        if (bloom == null || beacon == null || !beacon.IsIgnited) return;
        t = Mathf.Min(1f, t + Time.deltaTime / rampTime);
        bloom.intensity.value = Mathf.Lerp(baseIntensity, peakIntensity, t);
    }
}