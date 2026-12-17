
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EnemyProximityAudio : MonoBehaviour
{
    public float maxDistance = 12f;
    public float maxVolume = 0.8f;

    AudioSource src;
    float timer;
    float nearest = 999f;

    void Awake()
    {
        src = GetComponent<AudioSource>();
        src.loop = true;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            timer = 0.25f;
            nearest = 999f;

            foreach (var w in GameObject.FindGameObjectsWithTag("Wanderer"))
                nearest = Mathf.Min(nearest,
                    Vector3.Distance(transform.position, w.transform.position));
        }

        src.volume = (1f - Mathf.Clamp01(nearest / maxDistance)) * maxVolume;
    }
}
