using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(NavMeshAgent))]
public class WandererFootsteps : MonoBehaviour
{
    public AudioClip[] steps;
    public float strideLength = 1.6f;
    public float volume = 0.8f;

    NavMeshAgent agent;
    AudioSource src;
    float travelled;

    void Awake() { agent = GetComponent<NavMeshAgent>(); src = GetComponent<AudioSource>(); }

    void Update()
    {
        if (steps == null || steps.Length == 0) return;
        travelled += agent.velocity.magnitude * Time.deltaTime;
        if (travelled >= strideLength)
        {
            travelled = 0f;
            src.PlayOneShot(steps[Random.Range(0, steps.Length)], volume);   // the 3D rolloff makes it louder when close
        }
    }
}
