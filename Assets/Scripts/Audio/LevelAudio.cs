using UnityEngine;

public class LevelAudio : MonoBehaviour
{
    public AudioClip ambientClip;
    void Start() { if (AudioManager.I != null) AudioManager.I.SetAmbient(ambientClip); }
}