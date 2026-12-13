using UnityEngine;

[CreateAssetMenu(menuName = "LastFlame/Game Balance")]
public class GameBalanceConfig : ScriptableObject
{
    [Header("Flame")]
    public float baseDecay = 2f;
    public float sprintDecayMultiplier = 2f;
    public float fuelAmount = 25f;

    [Header("Player")]
    public float walkSpeed = 3.5f;
    public float sprintBonus = 1.5f;
    public float crouchPenalty = 1f;

    [Header("Health")]
    public float healthDrainPerSecond = 10f;

    [Header("Respawn and braziers")]
    public float respawnEnergy = 50f;
    public float brazierMinRefill = 50f;
}
