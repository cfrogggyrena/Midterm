using UnityEngine;

public class WanderBehaviour : SeekBehaviour
{
    [Header("Wander Settings")]
    [Min(0f)]
    public float wanderDistance = 2f;

    [Min(0f)]
    public float wanderRadius = 1f;

    [Min(0f)]
    public float wanderJitter = 2f;

    private Vector3 wanderOffset;
    private bool hasWanderOffset;

    private void OnEnable()
    {
        hasWanderOffset = false;
    }

    public override Vector3 CalculateForce()
    {
        if (steeringAgent == null)
            return Vector3.zero;

        if (!hasWanderOffset)
            InitializeWanderOffset();

        float jitter = wanderJitter * Time.deltaTime;

        wanderOffset += new Vector3(
            Random.Range(-1f, 1f) * jitter,
            0f,
            Random.Range(-1f, 1f) * jitter
        );

        if (wanderOffset.sqrMagnitude < 0.0001f)
            wanderOffset = Vector3.forward;

        wanderOffset =
            wanderOffset.normalized * wanderRadius;

        Vector3 localTarget = new Vector3(
            wanderOffset.x,
            0f,
            wanderDistance + wanderOffset.z
        );

        target = transform.TransformPoint(localTarget);

        return CalculateForceTowards(target, 0f);
    }

    private void InitializeWanderOffset()
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);

        wanderOffset = new Vector3(
            Mathf.Cos(angle),
            0f,
            Mathf.Sin(angle)
        );

        hasWanderOffset = true;
    }

    protected override void OnDrawGizmosSelected()
    {
        Vector3 center = transform.TransformPoint(
            Vector3.forward * wanderDistance
        );

        Gizmos.color = Color.yellow;

        Vector3 previousPoint =
            center + transform.right * wanderRadius;

        for (int i = 1; i <= 24; i++)
        {
            float angle = i * Mathf.PI * 2f / 24f;

            Vector3 point = center +
                transform.right *
                (Mathf.Cos(angle) * wanderRadius) +
                transform.forward *
                (Mathf.Sin(angle) * wanderRadius);

            Gizmos.DrawLine(previousPoint, point);

            previousPoint = point;
        }

        base.OnDrawGizmosSelected();
    }
}