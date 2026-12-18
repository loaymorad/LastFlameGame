using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager I { get; private set; }

    public AudioClip drone;
    public AudioMixerGroup ambientGroup;
    public AudioMixerGroup sfxGroup;

    AudioSource sfx;
    AudioSource ambient;

    void Awake()
    {
        if (I != null) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.outputAudioMixerGroup = sfxGroup;

        ambient = gameObject.AddComponent<AudioSource>();
        ambient.outputAudioMixerGroup = ambientGroup;
        ambient.loop = true;
        ambient.volume = 0.5f;
        SetAmbient(drone);
    }

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip != null) sfx.PlayOneShot(clip, volume);
    }

    public void SetAmbient(AudioClip clip)
    {
        if (clip == null || ambient.clip == clip) return;
        ambient.clip = clip;
        ambient.Play();
    }
}