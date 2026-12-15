using UnityEngine;
using Unity.Behavior;

public class GoalSpawner : MonoBehaviour
{
    [Header("Maze Reference")]
    public MazeGenerator mazeGenerator;

    [Header("Goal Settings")]
    public GameObject goalPrefab;

    [Min(0f)]
    public float spawnHeight = 0.5f;

    [Header("Spawn Safety")]
    [Min(0.1f)]
    public float clearanceRadius = 0.75f;

    public LayerMask obstacleLayers;

    [Header("Player Settings")]
    public Transform player;

    [Min(0f)]
    public float minimumPlayerDistance = 10f;

    [Header("Generation")]
    public bool spawnOnStart = true;

    private GameObject currentGoal;

    private void Start()
    {
        if (spawnOnStart)
        {
            SpawnGoal();
        }
    }

    public void SpawnGoal()
    {
        if (mazeGenerator == null)
        {
            Debug.LogError("Goal Spawner: MazeGenerator is missing!");
            return;
        }

        if (goalPrefab == null)
        {
            Debug.LogError("Goal Spawner: Goal Prefab is missing!");
            return;
        }

        Transform maze =
            mazeGenerator.transform.Find("Generated Maze");

        if (maze == null)
        {
            Debug.LogError(
                "Goal Spawner: Generated Maze was not found!"
            );
            return;
        }

        Transform mazeFloor = maze.Find("Maze Floor");
        Renderer floorRenderer = mazeFloor != null
            ? mazeFloor.GetComponent<Renderer>()
            : null;

        if (floorRenderer == null)
        {
            Debug.LogError(
                "Goal Spawner: Maze Floor renderer was not found!"
            );
            return;
        }

        Bounds floorBounds = floorRenderer.bounds;
        int width = mazeGenerator.width;
        int height = mazeGenerator.height;
        float cellWidth = floorBounds.size.x / width;
        float cellDepth = floorBounds.size.z / height;

        // build a list of valid spawn locations
        System.Collections.Generic.List<Vector3> validPositions =
            new System.Collections.Generic.List<Vector3>();

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector3 worldPosition = new Vector3(
                    floorBounds.min.x + (x + 0.5f) * cellWidth,
                    floorBounds.max.y + spawnHeight,
                    floorBounds.min.z + (z + 0.5f) * cellDepth
                );

                // Check distance from player
                if (player != null)
                {
                    Vector3 a = player.position;
                    Vector3 b = worldPosition;

                    a.y = 0f;
                    b.y = 0f;

                    if (Vector3.Distance(a, b) <
                        minimumPlayerDistance)
                    {
                        continue;
                    }
                }

                // Check if a wall overlaps the spawn location.
                bool blocked = Physics.CheckSphere(
                    worldPosition,
                    clearanceRadius,
                    obstacleLayers,
                    QueryTriggerInteraction.Ignore
                );

                if (blocked)
                {
                    continue;
                }

                validPositions.Add(worldPosition);
            }
        }

        if (validPositions.Count == 0)
        {
            Debug.LogError(
                "Goal Spawner: No valid spawn locations found!"
            );
            return;
        }

        int randomIndex = Random.Range(0, validPositions.Count);
        Vector3 spawnPosition = validPositions[randomIndex];

        if (currentGoal != null)
        {
            Destroy(currentGoal);
        }

        currentGoal = Instantiate(
            goalPrefab,
            spawnPosition,
            Quaternion.identity,
            maze
        );
        currentGoal.name = "Maze Goal";

        SetSteeringAgentsTarget(currentGoal);

        GoalTrigger goalTrigger = currentGoal.GetComponent<GoalTrigger>();
        if (goalTrigger == null)
        {
            goalTrigger = currentGoal.AddComponent<GoalTrigger>();
        }

        goalTrigger.gameManager = FindAnyObjectByType<GameManager>();
        if (goalTrigger.gameManager == null)
        {
            Debug.LogError(
                "Goal Spawner: GameManager was not found; the goal cannot complete the level.",
                currentGoal
            );
        }

        if (currentGoal.GetComponent<Collider>() == null)
        {
            SphereCollider sphereCollider = currentGoal.AddComponent<SphereCollider>();
            sphereCollider.radius = clearanceRadius;
        }

        foreach (Collider goalCollider in currentGoal.GetComponentsInChildren<Collider>())
        {
            goalCollider.isTrigger = true;
        }
    }

    private void SetSteeringAgentsTarget(GameObject goal)
    {
        SteeringAgent[] steeringAgents =
            FindObjectsByType<SteeringAgent>();
        BehaviorGraphAgent[] behaviorGraphAgents =
            FindObjectsByType<BehaviorGraphAgent>();

        foreach (SteeringAgent steeringAgent in steeringAgents)
        {
            bool targetAssigned = false;

            foreach (BehaviorGraphAgent behaviorGraphAgent in behaviorGraphAgents)
            {
                if (!behaviorGraphAgent.GetVariable<GameObject>(
                        "Self",
                        out BlackboardVariable<GameObject> self) ||
                    self.Value != steeringAgent.gameObject)
                {
                    continue;
                }

                if (!behaviorGraphAgent.GetVariable<GameObject>(
                        "WanderCentre",
                        out BlackboardVariable<GameObject> wanderCentre))
                {
                    Debug.LogError(
                        "Goal Spawner: BehaviorGraphAgent has no WanderCentre variable.",
                        behaviorGraphAgent
                    );
                    continue;
                }

                wanderCentre.Value = goal;
                targetAssigned = true;
            }

            if (!targetAssigned)
            {
                Debug.LogError(
                    "Goal Spawner: No BehaviorGraphAgent has a Self variable referencing this SteeringAgent's GameObject.",
                    steeringAgent
                );
            }
        }
    }
}