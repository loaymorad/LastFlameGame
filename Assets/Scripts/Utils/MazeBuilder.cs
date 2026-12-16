using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MazeBuilder : MonoBehaviour
{
    public GameObject wallBlockPrefab;      // 3 x 3 x 3 cube on the Obstacle layer
    public float cell = 3f;
    [TextArea(12, 30)] public string map;   // # = wall, anything else = floor

    [ContextMenu("Build Maze")]
    public void Build()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);

        string[] rows = map.Replace("\r", "").Split('\n');
        for (int z = 0; z < rows.Length; z++)
        {
            for (int x = 0; x < rows[z].Length; x++)
            {
                if (rows[z][x] != '#') continue;
                Vector3 pos = transform.position + new Vector3(x * cell, 1.5f, (rows.Length - 1 - z) * cell);
#if UNITY_EDITOR
                var go = (GameObject)PrefabUtility.InstantiatePrefab(wallBlockPrefab, transform);
                go.transform.position = pos;
#else
                Instantiate(wallBlockPrefab, pos, Quaternion.identity, transform);
#endif
            }
        }
    }
}
