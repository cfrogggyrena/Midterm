using UnityEngine;
using UnityEngine.AI;

public class SeekBehaviour : SteeringBehaviourBase
{
    [Header("Seek Settings")]
    [Min(0f)]
    public float arrivalRadius = 0.75f;

    [Header("Maze Navigation")]
    public bool useNavMeshPath = true;

    [Min(0.1f)]
    public float waypointRadius = 0.5f;

    [Min(0.1f)]
    public float pathUpdateInterval = 0.3f;

    private NavMeshPath path;
    private int waypointIndex;
    private float nextPathUpdate;
    private Vector3 previousTarget;
    private bool hasPath;

    protected virtual void Awake()
    {
        path = new NavMeshPath();
    }

    public override Vector3 CalculateForce()
    {
        if (steeringAgent == null)
            return Vector3.zero;

        Vector3 destination = target;

        if (useNavMeshPath)
        {
            UpdatePath();

            if (!hasPath)
                return Vector3.zero;

            destination = GetNextWaypoint();
        }

        // Slow down near the actual goal, not every corner.
        float slowingRadius =
            Vector3.Distance(transform.position, target)
                <= arrivalRadius
                ? arrivalRadius
                : 0f;

        return CalculateForceTowards(destination, slowingRadius);
    }

    protected Vector3 CalculateForceTowards(
        Vector3 targetPosition,
        float slowingRadius
    )
    {
        if (steeringAgent == null)
            return Vector3.zero;

        Vector3 toTarget = targetPosition - transform.position;

        if (steeringAgent.disable_Y_Velocity)
            toTarget.y = 0f;

        float distance = toTarget.magnitude;
        float desiredSpeed = steeringAgent.maxSpeed;

        if (slowingRadius > 0f && distance < slowingRadius)
        {
            desiredSpeed *= distance / slowingRadius;
        }

        Vector3 desiredVelocity =
            distance > Mathf.Epsilon
                ? toTarget / distance * desiredSpeed
                : Vector3.zero;

        Vector3 currentVelocity = steeringAgent.velocity;

        if (steeringAgent.disable_Y_Velocity)
            currentVelocity.y = 0f;

        return desiredVelocity - currentVelocity;
    }

    private void UpdatePath()
    {
        if (path == null)
            path = new NavMeshPath();

        if (Time.time < nextPathUpdate &&
            Vector3.Distance(previousTarget, target) < 0.1f)
        {
            return;
        }

        nextPathUpdate = Time.time + pathUpdateInterval;
        previousTarget = target;

        hasPath = false;

        if (!NavMesh.SamplePosition(
            transform.position,
            out NavMeshHit startHit,
            1.5f,
            NavMesh.AllAreas))
        {
            return;
        }

        if (!NavMesh.SamplePosition(
            target,
            out NavMeshHit endHit,
            1.5f,
            NavMesh.AllAreas))
        {
            return;
        }

        bool success = NavMesh.CalculatePath(
            startHit.position,
            endHit.position,
            NavMesh.AllAreas,
            path
        );

        hasPath =
            success &&
            path.status == NavMeshPathStatus.PathComplete &&
            path.corners.Length > 0;

        if (hasPath)
        {
            waypointIndex = path.corners.Length > 1 ? 1 : 0;
        }
    }

    private Vector3 GetNextWaypoint()
    {
        Vector3[] corners = path.corners;

        while (waypointIndex < corners.Length - 1)
        {
            Vector3 difference =
                corners[waypointIndex] - transform.position;

            difference.y = 0f;

            if (difference.magnitude > waypointRadius)
                break;

            waypointIndex++;
        }

        return corners[waypointIndex];
    }

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;

        Gizmos.DrawSphere(target, 0.12f);
        Gizmos.DrawLine(transform.position, target);

        if (!Application.isPlaying || !hasPath || path == null)
            return;

        Gizmos.color = Color.cyan;

        Vector3[] corners = path.corners;

        for (int i = 0; i < corners.Length - 1; i++)
        {
            Gizmos.DrawLine(corners[i], corners[i + 1]);
            Gizmos.DrawSphere(corners[i], 0.12f);
        }
    }
}