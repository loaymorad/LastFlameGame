using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    // One shared copy per level: CheckpointManager.I
    public static CheckpointManager I { get; private set; }

    public float respawnEnergy = 50f;   // flame we give the player after dying

    Vector3 startPos;        // where the level began
    Vector3 checkpointPos;   // last brazier the player lit
    bool hasCheckpoint;

    void Awake()
    {
        I = this;
    }

    void Start()
    {
        // Remember where the player started, in case no brazier is lit yet.
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            startPos = player.transform.position;
    }

    // A brazier calls this when the player lights it.
    public void SetCheckpoint(Vector3 pos)
    {
        checkpointPos = pos;
        hasCheckpoint = true;
    }

    // Called by the Retry button on the Game Over screen.
    public void Respawn()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
            return;

        // A CharacterController fights against teleporting,
        // so we switch it off, move the player, then switch it back on.
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        player.transform.position = hasCheckpoint ? checkpointPos : startPos;
        cc.enabled = true;

        // Give the player a fresh start: flame, health, controls.
        player.GetComponent<FlameSystem>().SetEnergy(respawnEnergy);
        player.GetComponent<PlayerHealth>().ResetHealth();

        PlayerController controller = player.GetComponent<PlayerController>();
        if (controller != null)
            controller.inputEnabled = true;

        // Enemies calm down and go back to patrolling.
        foreach (WandererAI wanderer in FindObjectsByType<WandererAI>(FindObjectsSortMode.None))
            wanderer.ResetToPatrol();

        GameManager.I.SetState(GameState.Playing);
    }
}