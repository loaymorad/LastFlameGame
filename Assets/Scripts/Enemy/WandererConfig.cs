using UnityEngine;

[CreateAssetMenu(menuName = "LastFlame/Wanderer Config")]
public class WandererConfig : ScriptableObject
{
    public float patrolSpeed = 2.5f;
    public float chaseSpeed = 4.2f;
    public float crouchMultiplier = 0.7f;
    public float giveUpExtraDistance = 3f;
    public float giveUpTime = 4f;
    public float repelDamage = 30f;
    public float respawnDelay = 20f;
}
