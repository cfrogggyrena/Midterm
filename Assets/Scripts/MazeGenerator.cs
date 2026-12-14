using UnityEngine;
using UnityEngine.ProBuilder;
using System.Collections.Generic;
using Unity.AI.Navigation;


public class MazeGenerator : MonoBehaviour
{
    [Header("Maze Dimensions")]
    [Min(2)] public int width = 10;
    [Min(2)] public int height = 10;



    [Header("Wall Settings")]
    [Min(2f)] public float cellSize = 5f;
    [Min(0.1f)] public float wallHeight = 4f;
    [Min(0.05f)] public float wallThickness = 0.3f;



    [Header("ProBuilder Objects")]
    public GameObject wallPrefab;
    public GameObject floorPrefab;


    [Header("Generation Settings")]
    public bool randomSeed = true;
    public int seed = 12345;

    [Range(0f, 0.3f)]
    public float extraConnections = 0.1f;

    private Cell[,] cells;
    private Transform mazeParent;


    //navmesh
    public NavMeshSurface navMeshSurface;

    private class Cell
    {
        public bool visited;

        public bool north = true;
        public bool south = true;
        public bool east = true;
        public bool west = true;
    }

    [ContextMenu("Generate Maze")]
    public void GenerateMaze()
    {

        width = Mathf.Max(2, width);
        height = Mathf.Max(2, height);
        cellSize = Mathf.Max(2f, cellSize);
        wallThickness = Mathf.Clamp(
            wallThickness, 0.05f, cellSize * 0.25f
        );

        cells = new Cell[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                cells[x, y] = new Cell();
            }
        }

        mazeParent = new GameObject("Generated Maze").transform;
        mazeParent.SetParent(transform, false);

        int actualSeed = randomSeed
            ? System.Environment.TickCount
            : seed;

        System.Random random = new System.Random(actualSeed);

        GeneratePaths(random);
        AddExtraConnections(random);
        BuildMaze();

        Debug.Log("Maze generated successfully!");
    }

    void GeneratePaths(System.Random random)
    {
        Stack<Vector2Int> stack = new Stack<Vector2Int>();

        Vector2Int current = new Vector2Int(0, 0);

        cells[0, 0].visited = true;
        stack.Push(current);

        while (stack.Count > 0)
        {
            current = stack.Peek();

            List<Vector2Int> neighbors =
                new List<Vector2Int>();

            int x = current.x;
            int y = current.y;

            if (x > 0 && !cells[x - 1, y].visited)
                neighbors.Add(new Vector2Int(x - 1, y));

            if (x < width - 1 && !cells[x + 1, y].visited)
                neighbors.Add(new Vector2Int(x + 1, y));

            if (y > 0 && !cells[x, y - 1].visited)
                neighbors.Add(new Vector2Int(x, y - 1));

            if (y < height - 1 && !cells[x, y + 1].visited)
                neighbors.Add(new Vector2Int(x, y + 1));

            if (neighbors.Count == 0)
            {
                stack.Pop();
                continue;
            }

            Vector2Int next =
                neighbors[random.Next(neighbors.Count)];

            RemoveWalls(current, next);

            cells[next.x, next.y].visited = true;

            stack.Push(next);
        }
    }

    void RemoveWalls(Vector2Int a, Vector2Int b)
    {
        if (b.x > a.x)
        {
            cells[a.x, a.y].east = false;
            cells[b.x, b.y].west = false;
        }
        else if (b.x < a.x)
        {
            cells[a.x, a.y].west = false;
            cells[b.x, b.y].east = false;
        }
        else if (b.y > a.y)
        {
            cells[a.x, a.y].north = false;
            cells[b.x, b.y].south = false;
        }
        else
        {
            cells[a.x, a.y].south = false;
            cells[b.x, b.y].north = false;
        }
    }

    void AddExtraConnections(System.Random random)
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (x < width - 1 &&
                    cells[x, y].east &&
                    random.NextDouble() < extraConnections)
                {
                    RemoveWalls(
                        new Vector2Int(x, y),
                        new Vector2Int(x + 1, y)
                    );
                }

                if (y < height - 1 &&
                    cells[x, y].north &&
                    random.NextDouble() < extraConnections)
                {
                    RemoveWalls(
                        new Vector2Int(x, y),
                        new Vector2Int(x, y + 1)
                    );
                }
            }
        }
    }

    void BuildMaze()
    {
        float totalWidth = width * cellSize;
        float totalHeight = height * cellSize;

        CreateCube(
            "Maze Floor",
            new Vector3(
                totalWidth / 2f,
                -0.1f,
                totalHeight / 2f
            ),
            new Vector3(
                totalWidth,
                0.2f,
                totalHeight
            ),
            floorPrefab
        );

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Cell cell = cells[x, y];

                float posX = x * cellSize;
                float posZ = y * cellSize;

                if (cell.north)
                {
                    CreateWall(
                        new Vector3(
                            posX + cellSize / 2f,
                            wallHeight / 2f,
                            posZ + cellSize
                        ),
                        new Vector3(
                            cellSize + wallThickness,
                            wallHeight,
                            wallThickness
                        )
                    );
                }

                if (cell.east)
                {
                    CreateWall(
                        new Vector3(
                            posX + cellSize,
                            wallHeight / 2f,
                            posZ + cellSize / 2f
                        ),
                        new Vector3(
                            wallThickness,
                            wallHeight,
                            cellSize + wallThickness
                        )
                    );
                }

                if (x == 0 && cell.west)
                {
                    CreateWall(
                        new Vector3(
                            posX,
                            wallHeight / 2f,
                            posZ + cellSize / 2f
                        ),
                        new Vector3(
                            wallThickness,
                            wallHeight,
                            cellSize + wallThickness
                        )
                    );
                }

                if (y == 0 && cell.south)
                {
                    CreateWall(
                        new Vector3(
                            posX + cellSize / 2f,
                            wallHeight / 2f,
                            posZ
                        ),
                        new Vector3(
                            cellSize + wallThickness,
                            wallHeight,
                            wallThickness
                        )
                    );
                }
            }
        }
    }

    void CreateWall(Vector3 position, Vector3 size)
    {
        CreateCube(
            "Maze Wall",
            position,
            size,
            wallPrefab
        );
    }

    void CreateCube(
        string objectName,
        Vector3 position,
        Vector3 size,
        GameObject prefab
    )
    {
        if (prefab == null)
        {
            Debug.LogWarning("Missing ProBuilder object: " + objectName);
            return;
        }

        GameObject obj = Instantiate(prefab, mazeParent);

        obj.name = objectName;

        obj.transform.localRotation = Quaternion.identity;
        obj.transform.localScale = Vector3.one;

        Renderer renderer = obj.GetComponentInChildren<Renderer>();

        if (renderer != null)
        {
            // Measure the actual size of the ProBuilder object.
            Vector3 originalSize = renderer.bounds.size;

            // Calculate the scale needed to reach the desired dimensions.
            Vector3 newScale = new Vector3(
                originalSize.x > 0 ? size.x / originalSize.x : 1f,
                originalSize.y > 0 ? size.y / originalSize.y : 1f,
                originalSize.z > 0 ? size.z / originalSize.z : 1f
            );

            obj.transform.localScale = newScale;
        }

        // Position the object using the center of its visible geometry.
        renderer = obj.GetComponentInChildren<Renderer>();

        if (renderer != null)
        {
            Vector3 offset = position - renderer.bounds.center;
            obj.transform.position += offset;
        }
        else
        {
            obj.transform.localPosition = position;
        }

        obj.SetActive(true);

        if (navMeshSurface != null)
        {
            navMeshSurface.BuildNavMesh();
        }
    }
}
