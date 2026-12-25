using UnityEngine;

public class MinimapProxy : MonoBehaviour
{
    public Material wallMaterial;
    public Material floorMaterial;
    public Vector2 floorCenter = Vector2.zero;
    public Vector2 floorSize = new Vector2(200f, 200f);

    void Start()
    {
        int minimapLayer = LayerMask.NameToLayer("Minimap");
        int obstacleLayer = LayerMask.NameToLayer("Obstacle");

        if (floorMaterial != null)
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(floor.GetComponent<Collider>());
            floor.layer = minimapLayer;
            floor.transform.SetParent(transform);
            floor.transform.position = new Vector3(floorCenter.x, -0.5f, floorCenter.y);
            floor.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            floor.transform.localScale = new Vector3(floorSize.x, floorSize.y, 1f);
            floor.GetComponent<Renderer>().sharedMaterial = floorMaterial;
        }

        foreach (var box in FindObjectsByType<BoxCollider>(FindObjectsSortMode.None))
        {
            if (box.gameObject.layer != obstacleLayer) continue;

            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(q.GetComponent<Collider>());
            q.layer = minimapLayer;
            q.transform.SetParent(transform);

            Transform t = box.transform;
            Vector3 center = t.TransformPoint(box.center);
            q.transform.position = new Vector3(center.x, 5f, center.z);
            q.transform.rotation = Quaternion.Euler(90f, t.eulerAngles.y, 0f);
            q.transform.localScale = new Vector3(
                box.size.x * t.lossyScale.x,
                box.size.z * t.lossyScale.z,
                1f);
            q.GetComponent<Renderer>().sharedMaterial = wallMaterial;
        }
    }
}