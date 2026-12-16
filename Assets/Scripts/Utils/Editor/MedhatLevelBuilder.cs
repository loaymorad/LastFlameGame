// Last Flame: A. Medhat's part (level kit, Test_Room, Level 1, Level 2, NavMesh).
// Menu: Last Flame > Medhat > ...
// Put this file in Assets/_Project/Scripts/Utils/Editor/ (the folder must be named "Editor").
using System.Collections.Generic;
using System.IO;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public static class MedhatLevelBuilder
{
    const string _Root = "Assets/";
    const string PrefabDir = _Root + "Prefabs/";
    const string MatDir = _Root + "Materials/";
    const string SceneDir = _Root + "Scenes/";

    static GameObject floorTile, wallSeg, wallLong, wallBlock, pillar;
    static readonly List<string> missing = new List<string>();

    // ------------------------------------------------------------ menu
    [MenuItem("Last Flame/Medhat/1 Build Level Kit")]
    public static void BuildKit()
    {
        EnsureLayers();
        foreach (var d in new[] { PrefabDir, MatDir, SceneDir }) EnsureFolder(d);

        var floorM = Mat("Floor_Dark", Hex("1A1A1F"));
        var wallM = Mat("Wall_Grey", Hex("2A2A33"));

        floorTile = MakePrefab("FloorTile", new Vector3(6, 1, 6), floorM, false);
        wallSeg = MakePrefab("WallSegment", new Vector3(3, 3, 0.5f), wallM, true);
        wallLong = MakeVariant("WallSegment_Long", wallSeg, new Vector3(6, 3, 0.5f));
        wallBlock = MakeVariant("WallBlock", wallSeg, new Vector3(3, 3, 3));
        pillar = MakeVariant("Pillar", wallSeg, new Vector3(1, 3, 1));
        AssetDatabase.SaveAssets();
        Debug.Log("[Medhat] Level kit ready: FloorTile, WallSegment, WallSegment_Long, WallBlock, Pillar.");
    }

    [MenuItem("Last Flame/Medhat/2 Build Test_Room")]
    public static void BuildTestRoom()
    {
        var scene = NewScene(new Vector3(15, 26, 2), 65);
        var env = NewEnv();
        Floor(env, 3, 3, 5, 5);                       // 30 x 30
        Perimeter(env, 0, 30, 0, 30);

        // small maze corner (S-shaped corridor, 3 wide, one turn, dead end)
        WallX(env, 18, 21, wallLong); WallX(env, 24, 21, wallLong);      // H1
        WallX(env, 21, 24, wallLong); WallX(env, 27, 24, wallLong);      // H2
        WallZ(env, 15, 24, wallLong); WallZ(env, 15, 28.5f, wallSeg);    // V1
        WallZ(env, 18, 27, wallLong);                                    // V2

        new GameObject("PlayerSpawn").transform.position = new Vector3(2, 0, 2);
        var gp = Root("Gameplay");
        Spawn("Player", new Vector3(2, 0, 2), gp);
        foreach (var p in new[] { new Vector3(8, 0.5f, 8), new Vector3(22, 0.5f, 6), new Vector3(6, 0.5f, 22), new Vector3(24, 0.5f, 12) })
            Spawn("FuelPickup", p, gp);
        var path = MakePath("Path_A", gp, new[] { new Vector3(10, 0, 10), new Vector3(20, 0, 10), new Vector3(20, 0, 16), new Vector3(10, 0, 16) });
        var w = Spawn("Wanderer", new Vector3(10, 0, 10), gp);
        SetRef(w, "WandererAI", "path", path);
        Optional("GlobalPost", gp); Optional("HUD", null); Optional("AudioManager", null);

        Finish(scene, env, "Test_Room");
    }

    [MenuItem("Last Flame/Medhat/3 Build Level1_FirstSpark")]
    public static void BuildLevel1()
    {
        // Field 42 wide (x -21..21), 264 long (z -6..258). Route runs along +Z.
        var scene = NewScene(new Vector3(0, 26, -10), 65);
        var env = NewEnv();
        Floor(env, -18, -3, 7, 44);
        Perimeter(env, -21, 21, -6, 258);

        var stoneM = Mat("Stone_Dark", Hex("23232B"));
        var glowM = Mat("Glow_Blue", Hex("2A6BFF"), true);
        var props = new GameObject("Props").transform; props.SetParent(env);

        // ring of stones (Wanderer 1 loops around it), route 20-60
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            Cube("RingStone" + i, props, new Vector3(8 + 5 * Mathf.Cos(a), 0.75f, 40 + 5 * Mathf.Sin(a)), new Vector3(2, 1.5f, 2), a * Mathf.Rad2Deg, stoneM, true);
        }
        Cube("RingGlow", props, new Vector3(8, 0.3f, 40), new Vector3(0.6f, 0.6f, 0.6f), 0, glowM, false);

        // ruin: x -13.5..13.5, z 105..186. Entrance gap 3 wide at x -1.5..1.5
        foreach (float x in new[] { -10.5f, -4.5f, 4.5f, 10.5f })
        {
            WallX(env, x, 105, wallLong);      // front wall with entrance
            WallX(env, x, 186, wallLong);      // back wall, gate gap in the middle
        }
        for (float z = 108; z <= 183; z += 6) { WallZ(env, -13.5f, z, wallLong); WallZ(env, 13.5f, z, wallLong); }

        // key side room (east, z 142..158), doorway 4 wide at z 148..152
        WallZ(env, 6, 145, wallLong); WallZ(env, 6, 155, wallLong);
        WallX(env, 9, 142, wallLong); WallX(env, 12, 142, wallSeg);
        WallX(env, 9, 158, wallLong); WallX(env, 12, 158, wallSeg);

        // courtyard: two pillars for Wanderer 2, broken walls (tilted 5-10 degrees)
        Inst(pillar, new Vector3(-5, 1.5f, 125), 0, env); Inst(pillar, new Vector3(5, 1.5f, 125), 0, env);
        Inst(wallSeg, new Vector3(-8, 1.5f, 143), 7, env); Inst(wallSeg, new Vector3(0, 1.5f, 160), -9, env);
        Inst(wallSeg, new Vector3(-7, 1.5f, 172), 5, env); Inst(wallSeg, new Vector3(8, 1.5f, 120), -6, env);
        Cube("RuinGlow1", props, new Vector3(-12.9f, 1.2f, 130), new Vector3(0.3f, 1.2f, 0.3f), 0, glowM, false);
        Cube("RuinGlow2", props, new Vector3(12.9f, 1.2f, 170), new Vector3(0.3f, 1.2f, 0.3f), 0, glowM, false);

        // stairs to the beacon (6 steps, 0.3 high each), beacon on top
        for (int i = 0; i < 6; i++)
            Cube("Step" + i, env, new Vector3(0, (i + 1) * 0.15f, 228 + i * 1.5f), new Vector3(6, (i + 1) * 0.3f, 1.5f), 0, stoneM, false);
        Cube("BeaconPlatform", env, new Vector3(0, 0.9f, 240), new Vector3(8, 1.8f, 6), 0, stoneM, false);

        new GameObject("PlayerSpawn").transform.position = Vector3.zero;
        var gp = Root("Gameplay");
        Spawn("Player", Vector3.zero, gp);
        Optional("GlobalPost", gp); Optional("HUD", null); Optional("AudioManager", null); Optional("CheckpointManager", null);

        // wanderers + paths (loops on the blue area)
        var p1 = MakePath("Path_1", gp, new[] { new Vector3(-3, 0, 40), new Vector3(8, 0, 29), new Vector3(19, 0, 40), new Vector3(8, 0, 51) });
        var w1 = Spawn("Wanderer", new Vector3(-3, 0, 40), gp); w1.name += "_1"; SetRef(w1, "WandererAI", "path", p1);
        var p2 = MakePath("Path_2", gp, new[] { new Vector3(-8, 0, 118), new Vector3(8, 0, 118), new Vector3(8, 0, 132), new Vector3(-8, 0, 132) });
        var w2 = Spawn("Wanderer", new Vector3(-8, 0, 118), gp); w2.name += "_2"; SetRef(w2, "WandererAI", "path", p2);

        // route table
        Spawn("WallNote", new Vector3(-20.6f, 1.5f, 85), gp, 90);
        Spawn("FuelPickup", new Vector3(-14, 0.5f, 95), gp);
        Spawn("Brazier", new Vector3(4, 0, 110), gp);
        Spawn("FuelPickup", new Vector3(-6, 0.5f, 136), gp);
        Spawn("FuelPickup", new Vector3(6, 0.5f, 136), gp);
        Spawn("Key", new Vector3(10, 0.5f, 150), gp);
        Spawn("FuelPickup", new Vector3(-8, 0.5f, 175), gp);
        Spawn("Brazier", new Vector3(4, 0, 180), gp);
        var gate = Spawn("Gate", new Vector3(0, 0, 186), gp);
        SetInt(gate, "Gate", "requiredKeys", 1); SetInt(gate, "Gate", "requiredBraziers", 0);
        Spawn("FuelPickup", new Vector3(0, 0.5f, 200), gp);
        Spawn("Beacon", new Vector3(0, 1.8f, 240), gp);
        Optional("BeaconFire", null);

        Finish(scene, env, "Level1_FirstSpark");
    }

    // maze map from the guide; S = start, E = exit
    const string MazeMap =
"###############\n#S....#.......#\n#.###.#.#####.#\n#.#...#.#...#.#\n#.#.###.#.#.#.#\n#.#.....#.#...#\n#.#######.#####\n#.#.......#...#\n#.#.#####.#.#.#\n#...#.....#.#.#\n###.#.###.#.#.#\n#...#...#...#E#\n###############";

    [MenuItem("Last Flame/Medhat/4 Build Level2_Ruins")]
    public static void BuildLevel2()
    {
        var scene = NewScene(new Vector3(21, 40, 8), 70);
        var env = NewEnv();
        EnsureKit();

        var mazeGo = new GameObject("Maze"); mazeGo.transform.SetParent(env);
        mazeGo.transform.position = Vector3.zero;
        var mb = mazeGo.AddComponent<MazeBuilder>();
        mb.wallBlockPrefab = wallBlock; mb.cell = 3f; mb.map = MazeMap;
        mb.Build();

        var floor = (GameObject)PrefabUtility.InstantiatePrefab(floorTile, env);
        floor.name = "MazeFloor";
        floor.transform.position = new Vector3(21, -0.5f, 18);
        floor.transform.localScale = new Vector3(45, 1, 39);

        var props = new GameObject("Props").transform; props.SetParent(env);
        var glowM = Mat("Glow_Blue", Hex("2A6BFF"), true);
        Cube("Crystal1", props, C(5, 3, 0.9f, 0.8f), new Vector3(0.5f, 1f, 0.5f), 20, glowM, false);
        Cube("Crystal2", props, C(9, 9, 0.9f, -0.8f), new Vector3(0.5f, 1f, 0.5f), 45, glowM, false);
        Cube("Crystal3", props, C(13, 7, 0.9f, 0.8f), new Vector3(0.5f, 1f, 0.5f), 10, glowM, false);

        // cell (col,row) -> world: X = col*3, Z = (13-1-row)*3. Spawn S = (3,0,33).
        new GameObject("PlayerSpawn").transform.position = C(1, 1);
        var gp = Root("Gameplay");
        Spawn("Player", C(1, 1), gp);
        Optional("GlobalPost", gp); Optional("HUD", null); Optional("AudioManager", null); Optional("CheckpointManager", null);

        // objective: 2 keys (dead ends), 3 braziers (separate areas), gate, beacon
        Spawn("Key", C(1, 11, 0, 0.5f), gp);
        Spawn("Key", C(7, 11, 0, 0.5f), gp);
        Spawn("Brazier", C(5, 5), gp);
        Spawn("Brazier", C(7, 9), gp);
        Spawn("Brazier", C(10, 1), gp);
        var gate = Spawn("Gate", C(13, 9), gp);
        SetInt(gate, "Gate", "requiredKeys", 2); SetInt(gate, "Gate", "requiredBraziers", 3);
        Spawn("Beacon", C(13, 11), gp);
        Optional("BeaconFire", null);

        // fuel (tight): two next to wanderer routes (rows 7 and 9)
        Spawn("FuelPickup", C(3, 5, 0, 0.5f), gp);
        Spawn("FuelPickup", C(9, 7, 0, 0.5f), gp);   // risky: on Wanderer 1 route
        Spawn("FuelPickup", C(8, 9, 0, 0.5f), gp);   // risky: on Wanderer 3 route
        Spawn("FuelPickup", C(11, 5, 0, 0.5f), gp);
        Spawn("FuelPickup", C(7, 1, 0, 0.5f), gp);

        // 3 wanderers (Sayed adds the waypoint paths) and 3 wall notes (first at ~85 units walked)
        Spawn("Wanderer", C(5, 7), gp).name += "_1";
        Spawn("Wanderer", C(9, 2), gp).name += "_2";
        Spawn("Wanderer", C(7, 9), gp).name += "_3";
        Spawn("WallNote", C(11, 7, 0, 1.3f), gp);                 // wall above (+Z), 28 cells = 84 units from S
        Spawn("WallNote", C(3, 3, 0, 1.3f), gp);                  // wall above (+Z)
        Spawn("WallNote", C(9, 9, 1.3f, 0), gp, 90);              // wall to the east (+X)

        Finish(scene, env, "Level2_Ruins");
    }

    [MenuItem("Last Flame/Medhat/5 Re-bake NavMesh (open scene)")]
    public static void RebakeOpenScene()
    {
        var env = GameObject.Find("Environment");
        if (env == null) { Debug.LogError("[Medhat] No 'Environment' object in this scene."); return; }
        Bake(env, SceneManager.GetActiveScene().name);
        EditorSceneManager.SaveOpenScenes();
    }

    [MenuItem("Last Flame/Medhat/Build All (kit + 3 scenes)")]
    public static void BuildAll()
    {
        BuildKit(); BuildTestRoom(); BuildLevel1(); BuildLevel2();
        if (missing.Count > 0)
            Debug.LogWarning("[Medhat] Stand-ins used for missing prefabs: " + string.Join(", ", new HashSet<string>(missing)) +
                             ". When the owner pushes the prefab, run Build again (Medhat owns these scenes).");
    }

    // ------------------------------------------------------------ scene helpers
    static Scene NewScene(Vector3 camPos, float pitch)
    {
        EnsureKit();
        missing.Clear();
        var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.skybox = null;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = Color.black;
        var cam = new GameObject("Main Camera");
        cam.tag = "MainCamera";
        var c = cam.AddComponent<Camera>();
        c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.black;
        cam.AddComponent<AudioListener>();
        cam.transform.SetPositionAndRotation(camPos, Quaternion.Euler(pitch, 0, 0));
        return s;
    }

    static Transform NewEnv() { return new GameObject("Environment").transform; }
    static Transform Root(string name) { return new GameObject(name).transform; }

    static void Finish(Scene scene, Transform env, string name)
    {
        MakeStatic(env);
        Bake(env.gameObject, name);
        EditorSceneManager.SaveScene(scene, SceneDir + name + ".unity");
        AssetDatabase.SaveAssets();
        Debug.Log("[Medhat] Saved " + SceneDir + name + ".unity and baked its NavMesh.");
    }

    static void Bake(GameObject env, string sceneName)
    {
        var s = env.GetComponent<NavMeshSurface>();
        if (s == null) s = env.AddComponent<NavMeshSurface>();
        s.agentTypeID = NavMesh.GetSettingsByIndex(0).agentTypeID;     // Humanoid
        s.collectObjects = CollectObjects.Children;                    // Current Object Hierarchy
        s.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        int gate = LayerMask.NameToLayer("Gate");
        s.layerMask = gate >= 0 ? ~(1 << gate) : ~0;                   // untick Gate in Include Layers
        s.BuildNavMesh();
        if (s.navMeshData != null && !AssetDatabase.Contains(s.navMeshData))
        {
            string p = SceneDir + sceneName + "_NavMesh.asset";
            AssetDatabase.DeleteAsset(p);
            AssetDatabase.CreateAsset(s.navMeshData, p);
        }
        EditorUtility.SetDirty(s);
    }

    static void MakeStatic(Transform t)
    {
        t.gameObject.isStatic = true;
        foreach (Transform c in t) MakeStatic(c);
    }

    static void Floor(Transform env, float x0, float z0, int nx, int nz)
    {
        var f = new GameObject("Floor").transform; f.SetParent(env);
        for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++)
            Inst(floorTile, new Vector3(x0 + 6 * i, -0.5f, z0 + 6 * j), 0, f);
    }

    static void Perimeter(Transform env, float xMin, float xMax, float zMin, float zMax)
    {
        var w = new GameObject("BoundaryWalls").transform; w.SetParent(env);
        for (float x = xMin + 3; x < xMax; x += 6) { Inst(wallLong, new Vector3(x, 1.5f, zMin), 0, w); Inst(wallLong, new Vector3(x, 1.5f, zMax), 0, w); }
        for (float z = zMin + 3; z < zMax; z += 6) { Inst(wallLong, new Vector3(xMin, 1.5f, z), 90, w); Inst(wallLong, new Vector3(xMax, 1.5f, z), 90, w); }
    }

    static void WallX(Transform env, float x, float z, GameObject prefab) { Inst(prefab, new Vector3(x, 1.5f, z), 0, env); }
    static void WallZ(Transform env, float x, float z, GameObject prefab) { Inst(prefab, new Vector3(x, 1.5f, z), 90, env); }

    static GameObject Inst(GameObject prefab, Vector3 pos, float yaw, Transform parent)
    {
        var g = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        g.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
        return g;
    }

    static GameObject Cube(string name, Transform parent, Vector3 pos, Vector3 scale, float yaw, Material m, bool obstacle)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name; g.transform.SetParent(parent);
        g.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = m;
        if (obstacle) g.layer = LayerMask.NameToLayer("Obstacle");
        return g;
    }

    // maze cell (col,row) -> world position, with optional offset
    static Vector3 C(float col, float row, float dx = 0, float dz = 0)
    {
        return new Vector3(col * 3 + dx, 0, (13 - 1 - row) * 3 + dz);
    }
    static Vector3 C(float col, float row, float y, float dx, float dz) { var v = C(col, row, dx, dz); v.y = y; return v; }

    // ------------------------------------------------------------ gameplay prefabs
    static GameObject FindPrefab(string name)
    {
        foreach (var guid in AssetDatabase.FindAssets(name + " t:Prefab"))
        {
            var p = AssetDatabase.GUIDToAssetPath(guid);
            if (Path.GetFileNameWithoutExtension(p) == name) return AssetDatabase.LoadAssetAtPath<GameObject>(p);
        }
        return null;
    }

    static GameObject Spawn(string name, Vector3 pos, Transform parent, float yaw = 0)
    {
        var pf = FindPrefab(name);
        GameObject go;
        if (pf != null)
        {
            go = (GameObject)PrefabUtility.InstantiatePrefab(pf, parent);
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
        }
        else
        {
            missing.Add(name);
            Vector3 sc; Color col;
            switch (name)
            {
                case "Player": sc = new Vector3(0.8f, 1.8f, 0.8f); col = Hex("3DA5FF"); break;
                case "Wanderer": sc = new Vector3(0.9f, 1.8f, 0.9f); col = Hex("FF3B3B"); break;
                case "FuelPickup": sc = new Vector3(0.4f, 0.4f, 0.4f); col = Hex("FFB300"); break;
                case "Key": sc = new Vector3(0.3f, 0.3f, 0.3f); col = Hex("FFE600"); break;
                case "Brazier": sc = new Vector3(0.8f, 0.8f, 0.8f); col = Hex("FF6A00"); break;
                case "Gate": sc = new Vector3(3, 3, 0.5f); col = Hex("9B30FF"); break;
                case "Beacon": sc = new Vector3(1.5f, 2, 1.5f); col = Hex("FFFFFF"); break;
                case "WallNote": sc = new Vector3(1, 0.7f, 0.1f); col = Hex("3DFF7A"); break;
                default: sc = Vector3.one; col = Color.grey; break;
            }
            go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name + "_STANDIN";
            go.transform.SetParent(parent);
            Object.DestroyImmediate(go.GetComponent<Collider>());      // stand-ins never block the player
            go.transform.localScale = sc;
            if (name != "WallNote") pos.y += sc.y / 2f;
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
            go.GetComponent<Renderer>().sharedMaterial = Mat("Standin_" + name, col, true);
            if (name == "Gate" && LayerMask.NameToLayer("Gate") >= 0) go.layer = LayerMask.NameToLayer("Gate");
            return go;
        }
        return go;
    }

    static void Optional(string name, Transform parent)
    {
        var pf = FindPrefab(name);
        if (pf == null) { missing.Add(name); Debug.LogWarning("[Medhat] Prefab '" + name + "' not found yet. Add it by hand or rebuild after it is pushed."); return; }
        PrefabUtility.InstantiatePrefab(pf, parent);
    }

    static System.Type TypeByName(string n)
    {
        foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies())
            foreach (var t in a.GetTypes()) if (t.Name == n && typeof(MonoBehaviour).IsAssignableFrom(t)) return t;
        return null;
    }

    static Component MakePath(string name, Transform parent, Vector3[] pts)
    {
        var o = new GameObject(name); o.transform.SetParent(parent);
        var wps = new Transform[pts.Length];
        for (int i = 0; i < pts.Length; i++)
        {
            var w = new GameObject("WP" + (i + 1)); w.transform.SetParent(o.transform);
            w.transform.position = pts[i]; wps[i] = w.transform;
        }
        var t = TypeByName("WaypointPath");
        if (t == null) { Debug.LogWarning("[Medhat] WaypointPath script not found (Sayed's). Waypoints created; add the component and fill Points."); return null; }
        var comp = o.AddComponent(t);
        var so = new SerializedObject(comp);
        var arr = so.FindProperty("points");
        arr.arraySize = pts.Length;
        for (int i = 0; i < pts.Length; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = wps[i];
        so.ApplyModifiedProperties();
        return comp;
    }

    static void SetRef(GameObject go, string typeName, string field, Object value)
    {
        if (value == null) return;
        foreach (var c in go.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (c == null || c.GetType().Name != typeName) continue;
            var so = new SerializedObject(c); var p = so.FindProperty(field);
            if (p != null) { p.objectReferenceValue = value; so.ApplyModifiedProperties(); }
        }
    }

    static void SetInt(GameObject go, string typeName, string field, int value)
    {
        foreach (var c in go.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (c == null || c.GetType().Name != typeName) continue;
            var so = new SerializedObject(c); var p = so.FindProperty(field);
            if (p != null) { p.intValue = value; so.ApplyModifiedProperties(); }
        }
    }

    // ------------------------------------------------------------ assets
    static void EnsureKit()
    {
        floorTile = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "FloorTile.prefab");
        wallSeg = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "WallSegment.prefab");
        wallLong = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "WallSegment_Long.prefab");
        wallBlock = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "WallBlock.prefab");
        pillar = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "Pillar.prefab");
        if (floorTile == null || wallSeg == null || wallLong == null || wallBlock == null || pillar == null) BuildKit();
    }

    static GameObject MakePrefab(string name, Vector3 scale, Material m, bool obstacle)
    {
        string path = PrefabDir + name + ".prefab";
        var ex = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (ex != null) return ex;
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name; go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = m;
        if (obstacle) go.layer = LayerMask.NameToLayer("Obstacle");
        var p = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return p;
    }

    static GameObject MakeVariant(string name, GameObject basePrefab, Vector3 scale)
    {
        string path = PrefabDir + name + ".prefab";
        var ex = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (ex != null) return ex;
        var inst = (GameObject)PrefabUtility.InstantiatePrefab(basePrefab);
        inst.name = name; inst.transform.localScale = scale;
        var p = PrefabUtility.SaveAsPrefabAsset(inst, path);
        Object.DestroyImmediate(inst);
        return p;
    }

    static Material Mat(string name, Color c, bool emissive = false)
    {
        EnsureFolder(MatDir);
        string p = MatDir + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(p);
        if (m == null)
        {
            var sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            m = new Material(sh);
            AssetDatabase.CreateAsset(m, p);
        }
        m.color = c;
        if (emissive) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c * 2f); }
        EditorUtility.SetDirty(m);
        return m;
    }

    static Color Hex(string h) { Color c; ColorUtility.TryParseHtmlString("#" + h, out c); return c; }

    static void EnsureLayers()
    {
        EnsureLayer("Obstacle", 8);
        EnsureLayer("Gate", 10);   // Enemy (9) is added in Part 0.4 by the team
    }

    static void EnsureLayer(string name, int idx)
    {
        var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var sp = tm.FindProperty("layers").GetArrayElementAtIndex(idx);
        if (sp.stringValue == name) return;
        if (string.IsNullOrEmpty(sp.stringValue)) { sp.stringValue = name; tm.ApplyModifiedProperties(); }
        else Debug.LogWarning("[Medhat] Layer slot " + idx + " already holds '" + sp.stringValue + "'. Expected '" + name + "'.");
    }

    static void EnsureFolder(string path)
    {
        path = path.TrimEnd('/');
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }
}
