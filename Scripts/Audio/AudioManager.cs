using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager I { get; private set; }

    [Header("Clips")]
    public AudioClip pickup;
    public AudioClip drone;

    AudioSource sfx;
    AudioSource ambient;

    void Awake()
    {
        if (I != null) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);

        sfx = gameObject.AddComponent<AudioSource>();
        ambient = gameObject.AddComponent<AudioSource>();
        ambient.loop = true;
        ambient.volume = 0.3f;
        if (drone != null) { ambient.clip = drone; ambient.Play(); }
    }

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip != null) sfx.PlayOneShot(clip, volume);
    }
}
