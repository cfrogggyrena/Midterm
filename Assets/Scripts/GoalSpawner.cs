using UnityEngine;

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
    public float clearanceRadius = 1f;


    [Min(1)]
    public int maxSpawnAttempts = 100;

    public LayerMask obstacleLayers;


    [Header("Player Distance")]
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


    [ContextMenu("Spawn Goal")]
    public void SpawnGoal()
    {
        if (mazeGenerator == null || goalPrefab == null)
        {
            Debug.LogWarning(
                "MazeGoalSpawner: Assign MazeGenerator and Goal Prefab."
            );

            return;
        }

        Transform generatedMaze =
            mazeGenerator.transform.Find("Generated Maze");

        if (generatedMaze == null)
        {
            Debug.LogWarning(
                "MazeGoalSpawner: Generate the maze before spawning the goal."
            );

            return;
        }

        // remove the previous goal
        if (currentGoal != null)
        {
            if (Application.isPlaying)
                Destroy(currentGoal);
            else
                DestroyImmediate(currentGoal);
        }

        // Try random cells until a safe location is found P
        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            //plsss work stupid randomizer
            int randomX = Random.Range(0, mazeGenerator.width);
            int randomZ = Random.Range(0, mazeGenerator.height);


            // calculate the center of the chosen maze cell.
            Vector3 localPosition = new Vector3(
                (randomX + 0.5f) * mazeGenerator.cellSize,
                spawnHeight,
                (randomZ + 0.5f) * mazeGenerator.cellSize
            );

            Vector3 spawnPosition =
                mazeGenerator.transform.TransformPoint(localPosition);

            // check distance from player 
            if (player != null)
            {
                Vector3 playerFlat = player.position;
                Vector3 spawnFlat = spawnPosition;

                playerFlat.y = 0f;
                spawnFlat.y = 0f;

                if (Vector3.Distance(playerFlat, spawnFlat)
                    < minimumPlayerDistance)
                {
                    continue;
                }
            }

            // check if the location overlaps walls or obstacles (my object spawned in a wall the first time lol)
            bool blocked = Physics.CheckSphere(
                spawnPosition,
                clearanceRadius,
                obstacleLayers,
                QueryTriggerInteraction.Ignore
            );

            if (blocked)
            {
                continue;
            }

            // valid position found
            currentGoal = Instantiate(
                goalPrefab,
                spawnPosition,
                Quaternion.identity,
                generatedMaze
            );

            currentGoal.name = "Maze Goal";

            //check if spawned
            Debug.Log(
                "Goal spawned successfully at cell: "
                + randomX + ", " + randomZ
            );

            return;
        }

        //in case it tries to spawn inside a wall again 
        Debug.LogWarning(
            "MazeGoalSpawner: Couldnt find a safe spawn location"
        );
    }
}