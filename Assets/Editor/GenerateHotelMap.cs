using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine.Rendering;

public class GenerateHotelMap : EditorWindow
{
// =====================================
// MAP SETTINGS
// =====================================

private const int MAP_SIZE = 60;
private const float WALL_HEIGHT = 3.5f;
private const float WALL_THICKNESS = 0.3f;
private const float DOOR_WIDTH = 2f;
private bool[,] walkable =
    new bool[MAP_SIZE, MAP_SIZE];
private Transform mapRoot;
private Material floorMaterial;
private Material wallMaterial;
// =====================================
// EDITOR WINDOW
// =====================================
[MenuItem("Hotel Nightmare/Generate Hotel Map")]
public static void ShowWindow()
{
    GetWindow<GenerateHotelMap>(
        "Hotel Map Generator"
    );
}
private void OnGUI()
{
    GUILayout.Label(
        "HOTEL NIGHTMARE",
        EditorStyles.boldLabel
    );
    GUILayout.Label("Hotel Map Generator V2");
    GUILayout.Space(10);
    EditorGUILayout.HelpBox(
        "Generate a 60 x 60 interconnected hotel map.",
        MessageType.Info
    );
    if (GUILayout.Button(
        "GENERATE HOTEL MAP V2",
        GUILayout.Height(40)))
    {
        GenerateMap();
    }
    GUILayout.Space(10);
    if (GUILayout.Button(
        "DELETE GENERATED MAP",
        GUILayout.Height(30)))
    {
        DeleteMap();
    }
}
// =====================================
// GENERATE MAP
// =====================================
private void GenerateMap()
{
    DeleteMap();
    InitializeMaterials();
    InitializeGrid();
    CreateMapRoot();
    CreateFloor();
    CreateWalls();
    CreateMarkers();
    ValidateConnectivity();
    Selection.activeGameObject =
        mapRoot.gameObject;
    Debug.Log(
        "Hotel Map V2 Generated Successfully!"
    );
}
// =====================================
// MATERIALS
// =====================================
private void InitializeMaterials()
{
    Shader shader = Shader.Find(
        "Universal Render Pipeline/Lit"
    );
    if (shader == null)
    {
        shader = Shader.Find("Standard");
    }
    floorMaterial = new Material(shader);
    floorMaterial.name =
        "Hotel_Floor_Material";
    floorMaterial.color =
        new Color(0.32f, 0.30f, 0.28f);
    wallMaterial = new Material(shader);
    wallMaterial.name =
        "Hotel_Wall_Material";
    wallMaterial.color =
        new Color(0.55f, 0.52f, 0.48f);
}
// =====================================
// MAP LAYOUT
// =====================================
private void InitializeGrid()
{
    walkable = new bool[MAP_SIZE, MAP_SIZE];
    // CENTRAL HALL
    AddRoom(-6, 6, -6, 6);
    // NORTH MAIN CORRIDOR
    AddCorridor(-1, 1, 7, 11);
    // RECEPTION
    AddRoom(-8, 8, 12, 18);
    // EXIT CORRIDOR
    AddCorridor(-1, 1, 19, 21);
    // EXIT ROOM
    AddRoom(-5, 5, 22, 27);
    // WEST CORRIDOR
    AddCorridor(-14, -7, -1, 1);
    // WEST GUEST ROOM
    AddRoom(-24, -15, -5, 5);
    // WEST STORAGE
    AddRoom(-23, -16, -14, -8);
    // WEST CONNECTION
    AddCorridor(-19, -17, -7, -6);
    AddCorridor(-19, -17, -16, -15);
    // EAST CORRIDOR
    AddCorridor(7, 14, -1, 1);
    // EAST GUEST ROOM
    AddRoom(15, 24, -5, 5);
    // EAST STORAGE
    AddRoom(16, 23, -14, -8);
    // EAST CONNECTION
    AddCorridor(17, 19, -7, -6);
    AddCorridor(17, 19, -16, -15);
    // SOUTH CROSS CORRIDOR
    AddCorridor(-19, 19, -18, -16);
    // SOUTH CENTRAL CORRIDOR
    AddCorridor(-1, 1, -19, -7);
    // PLAYER SPAWN ROOM
    AddRoom(-7, 7, -27, -20);
    // KITCHEN
    AddRoom(7, 15, -26, -20);
    AddCorridor(2, 6, -23, -21);
    // SECURITY ROOM
    AddRoom(-27, -20, 5, 12);
    AddCorridor(-19, -16, 6, 9);
    // ADDITIONAL CONNECTING CORRIDOR
    AddCorridor(-14, -7, 5, 7);
    // STORAGE CONNECTION
    AddCorridor(16, 19, 5, 7);
}
// =====================================
// ROOM
// =====================================
private void AddRoom(
    int minX,
    int maxX,
    int minZ,
    int maxZ)
{
    AddRect(minX, maxX, minZ, maxZ);
}
// =====================================
// CORRIDOR
// =====================================
private void AddCorridor(
    int minX,
    int maxX,
    int minZ,
    int maxZ)
{
    AddRect(minX, maxX, minZ, maxZ);
}
// =====================================
// GRID
// =====================================
private void AddRect(
    int minX,
    int maxX,
    int minZ,
    int maxZ)
{
    for (int x = minX; x <= maxX; x++)
    {
        for (int z = minZ; z <= maxZ; z++)
        {
            int gx = x + MAP_SIZE / 2;
            int gz = z + MAP_SIZE / 2;
            if (gx >= 0 && gx < MAP_SIZE &&
                gz >= 0 && gz < MAP_SIZE)
            {
                walkable[gx, gz] = true;
            }
        }
    }
}
// =====================================
// ROOT
// =====================================
private void CreateMapRoot()
{
    GameObject root = new GameObject(
        "Generated_HotelMap"
    );
    mapRoot = root.transform;
    CreateParent("Environment");
    CreateParent("Markers");
    CreateParent("Navigation");
}
private Transform CreateParent(string name)
{
    GameObject obj = new GameObject(name);
    obj.transform.SetParent(mapRoot);
    return obj.transform;
}
// =====================================
// FLOOR
// =====================================
private void CreateFloor()
{
    List<Vector3> vertices =
        new List<Vector3>();
    List<int> triangles =
        new List<int>();
    for (int x = 0; x < MAP_SIZE; x++)
    {
        for (int z = 0; z < MAP_SIZE; z++)
        {
            if (!walkable[x, z])
                continue;
            float wx = x - MAP_SIZE / 2f;
            float wz = z - MAP_SIZE / 2f;
            int index = vertices.Count;
            vertices.Add(new Vector3(wx, 0, wz));
            vertices.Add(new Vector3(wx + 1, 0, wz));
            vertices.Add(new Vector3(wx, 0, wz + 1));
            vertices.Add(new Vector3(wx + 1, 0, wz + 1));
            triangles.Add(index);
            triangles.Add(index + 2);
            triangles.Add(index + 1);
            triangles.Add(index + 1);
            triangles.Add(index + 2);
            triangles.Add(index + 3);
        }
    }
    Mesh mesh = new Mesh();
    mesh.name = "Hotel_Ground_Mesh";
    mesh.indexFormat =
        IndexFormat.UInt32;
    mesh.vertices = vertices.ToArray();
    mesh.triangles = triangles.ToArray();
    mesh.RecalculateNormals();
    GameObject ground = new GameObject("Ground");
    ground.transform.SetParent(
        mapRoot.Find("Environment")
    );
    MeshFilter filter =
        ground.AddComponent<MeshFilter>();
    filter.sharedMesh = mesh;
    MeshRenderer renderer =
        ground.AddComponent<MeshRenderer>();
    renderer.sharedMaterial = floorMaterial;
    MeshCollider collider =
        ground.AddComponent<MeshCollider>();
    collider.sharedMesh = mesh;
}
// =====================================
// OPTIMIZED WALL GENERATION
// =====================================
private void CreateWalls()
{
    Transform parent =
        mapRoot.Find("Environment");
    bool[,] horizontalProcessed =
        new bool[MAP_SIZE, MAP_SIZE];
    bool[,] verticalProcessed =
        new bool[MAP_SIZE, MAP_SIZE];
    for (int x = 0; x < MAP_SIZE; x++)
    {
        for (int z = 0; z < MAP_SIZE; z++)
        {
            if (!walkable[x, z])
                continue;
            // NORTH WALL
            if (!IsWalkable(x, z + 1) &&
                !horizontalProcessed[x, z])
            {
                int length = 1;
                while (
                    x + length < MAP_SIZE &&
                    walkable[x + length, z] &&
                    !IsWalkable(x + length, z + 1) &&
                    !horizontalProcessed[x + length, z]
                )
                {
                    length++;
                }
                for (int i = 0; i < length; i++)
                {
                    horizontalProcessed[x + i, z] = true;
                }
                float centerX =
                    x - MAP_SIZE / 2f + length / 2f;
                float worldZ =
                    z - MAP_SIZE / 2f + 1f;
                CreateWall(
                    new Vector3(
                        centerX,
                        WALL_HEIGHT / 2f,
                        worldZ
                    ),
                    new Vector3(
                        length,
                        WALL_HEIGHT,
                        WALL_THICKNESS
                    ),
                    parent
                );
            }
            // SOUTH WALL
            if (!IsWalkable(x, z - 1) &&
                !horizontalProcessed[x, z])
            {
                int length = 1;
                while (
                    x + length < MAP_SIZE &&
                    walkable[x + length, z] &&
                    !IsWalkable(x + length, z - 1) &&
                    !horizontalProcessed[x + length, z]
                )
                {
                    length++;
                }
                for (int i = 0; i < length; i++)
                {
                    horizontalProcessed[x + i, z] = true;
                }
                float centerX =
                    x - MAP_SIZE / 2f + length / 2f;
                float worldZ =
                    z - MAP_SIZE / 2f;
                CreateWall(
                    new Vector3(
                        centerX,
                        WALL_HEIGHT / 2f,
                        worldZ
                    ),
                    new Vector3(
                        length,
                        WALL_HEIGHT,
                        WALL_THICKNESS
                    ),
                    parent
                );
            }
            // EAST WALL
            if (!IsWalkable(x + 1, z) &&
                !verticalProcessed[x, z])
            {
                int length = 1;
                while (
                    z + length < MAP_SIZE &&
                    walkable[x, z + length] &&
                    !IsWalkable(x + 1, z + length) &&
                    !verticalProcessed[x, z + length]
                )
                {
                    length++;
                }
                for (int i = 0; i < length; i++)
                {
                    verticalProcessed[x, z + i] = true;
                }
                float worldX =
                    x - MAP_SIZE / 2f + 1f;
                float centerZ =
                    z - MAP_SIZE / 2f + length / 2f;
                CreateWall(
                    new Vector3(
                        worldX,
                        WALL_HEIGHT / 2f,
                        centerZ
                    ),
                    new Vector3(
                        WALL_THICKNESS,
                        WALL_HEIGHT,
                        length
                    ),
                    parent
                );
            }
            // WEST WALL
            if (!IsWalkable(x - 1, z) &&
                !verticalProcessed[x, z])
            {
                int length = 1;
                while (
                    z + length < MAP_SIZE &&
                    walkable[x, z + length] &&
                    !IsWalkable(x - 1, z + length) &&
                    !verticalProcessed[x, z + length]
                )
                {
                    length++;
                }
                for (int i = 0; i < length; i++)
                {
                    verticalProcessed[x, z + i] = true;
                }
                float worldX =
                    x - MAP_SIZE / 2f;
                float centerZ =
                    z - MAP_SIZE / 2f + length / 2f;
                CreateWall(
                    new Vector3(
                        worldX,
                        WALL_HEIGHT / 2f,
                        centerZ
                    ),
                    new Vector3(
                        WALL_THICKNESS,
                        WALL_HEIGHT,
                        length
                    ),
                    parent
                );
            }
        }
    }
}
// =====================================
// WALKABLE CHECK
// =====================================
private bool IsWalkable(int x, int z)
{
    if (x < 0 || x >= MAP_SIZE ||
        z < 0 || z >= MAP_SIZE)
        return false;
    return walkable[x, z];
}
// =====================================
// CREATE WALL
// =====================================
private void CreateWall(
    Vector3 position,
    Vector3 scale,
    Transform parent)
{
    GameObject wall =
        GameObject.CreatePrimitive(
            PrimitiveType.Cube
        );
    wall.name = "Wall";
    wall.transform.SetParent(parent);
    wall.transform.position = position;
    wall.transform.localScale = scale;
    wall.GetComponent<MeshRenderer>()
        .sharedMaterial = wallMaterial;
}
// =====================================
// MARKERS
// =====================================
private void CreateMarkers()
{
    Transform parent =
        mapRoot.Find("Markers");
    CreateMarker(
        "PlayerSpawn",
        new Vector3(0, 0.15f, -24),
        Color.green,
        parent
    );
    CreateMarker(
        "ExitDoor",
        new Vector3(0, 0.15f, 25),
        Color.red,
        parent
    );
    CreateMarker(
        "CentralHub",
        new Vector3(0, 0.15f, 0),
        Color.yellow,
        parent
    );
}
private void CreateMarker(
    string name,
    Vector3 position,
    Color color,
    Transform parent)
{
    GameObject marker =
        GameObject.CreatePrimitive(
            PrimitiveType.Cylinder
        );
    marker.name = name;
    marker.transform.SetParent(parent);
    marker.transform.position = position;
    marker.transform.localScale =
        new Vector3(1, 0.1f, 1);
    Renderer renderer =
        marker.GetComponent<Renderer>();
    Material mat = new Material(
        Shader.Find(
            "Universal Render Pipeline/Lit"
        )
    );
    mat.color = color;
    renderer.sharedMaterial = mat;
    DestroyImmediate(
        marker.GetComponent<Collider>()
    );
}
// =====================================
// CONNECTIVITY VALIDATION
// =====================================
private void ValidateConnectivity()
{
    Vector2Int start = new Vector2Int(
        MAP_SIZE / 2,
        MAP_SIZE / 2 - 24
    );
    bool[,] visited =
        new bool[MAP_SIZE, MAP_SIZE];
    Queue<Vector2Int> queue =
        new Queue<Vector2Int>();
    queue.Enqueue(start);
    visited[start.x, start.y] = true;
    int connectedCount = 0;
    Vector2Int[] directions =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };
    while (queue.Count > 0)
    {
        Vector2Int current = queue.Dequeue();
        connectedCount++;
        foreach (Vector2Int direction in directions)
        {
            Vector2Int next =
                current + direction;
            if (next.x < 0 ||
                next.x >= MAP_SIZE ||
                next.y < 0 ||
                next.y >= MAP_SIZE)
                continue;
            if (!walkable[next.x, next.y])
                continue;
            if (visited[next.x, next.y])
                continue;
            visited[next.x, next.y] = true;
            queue.Enqueue(next);
        }
    }
    int totalWalkable = 0;
    foreach (bool cell in walkable)
    {
        if (cell)
            totalWalkable++;
    }
    Debug.Log(
        "Connected Tiles: " + connectedCount +
        " / " + totalWalkable
    );
}
// =====================================
// DELETE
// =====================================
private void DeleteMap()
{
    GameObject oldMap =
        GameObject.Find("Generated_HotelMap");
    if (oldMap != null)
    {
        DestroyImmediate(oldMap);
    }
}

}