using UnityEngine;

[RequireComponent(typeof(Camera))]
public class MinimapCamera : MonoBehaviour
{
    public Transform player;
    public FlameSystem flame;
    public float height = 50f;

    [Header("Zoom follows the flame")]
    public float sizeAtFullFlame = 14f;   // large flame sees more of the map
    public float sizeAtNoFlame = 6f;      // small flame sees only what is close

    Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            if (player == null) player = p.transform;
            if (flame == null) flame = p.GetComponent<FlameSystem>();
        }
    }

    void LateUpdate()
    {
        if (player == null) return;
        transform.position = new Vector3(player.position.x, height, player.position.z);
        transform.rotation = Quaternion.Euler(90f, 0f, 0f);   // north always up

        if (flame != null)
            cam.orthographicSize = Mathf.Lerp(sizeAtNoFlame, sizeAtFullFlame, flame.Energy / 100f);
    }
}