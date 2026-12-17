using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Unity.Properties;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Patrol State Action", story: "[Patrol] between waypoints", category: "Action", id: "f93d62946f800b30e5c8866e435a06c1")]
public partial class PatrolStateAction : Action
{
    [SerializeReference] public BlackboardVariable<PatrolState> Patrol;
    private BehaviorGraphAgent behaviorGraphAgent;

    private BlackboardVariable<GameObject> npc;
    private BlackboardVariable<GameObject> waypointContainer;
    private BlackboardVariable<int> currentWaypoint;
    private BlackboardVariable<PatrolState> state;

    private NavMeshAgent agent;
    private Animator animator;
    private GameObject player;

    private Transform[] points;

    private static readonly int SpeedHash =
        Animator.StringToHash("Speed");

    protected override Status OnStart()
    {
        behaviorGraphAgent =
            GameObject.GetComponent<BehaviorGraphAgent>();

        if (behaviorGraphAgent == null ||
            behaviorGraphAgent.BlackboardReference == null ||
            !behaviorGraphAgent.BlackboardReference.GetVariable("NPC", out npc) ||
            !behaviorGraphAgent.BlackboardReference.GetVariable("WaypointContainer", out waypointContainer) ||
            !behaviorGraphAgent.BlackboardReference.GetVariable("CurrentWaypoint", out currentWaypoint) ||
            !behaviorGraphAgent.BlackboardReference.GetVariable("Patrol", out state))
        {
            Debug.LogError("Patrol: Required blackboard variables are missing.");
            return Status.Failure;
        }

        if (npc == null || npc.Value == null)
            return Status.Failure;

        if (waypointContainer == null || waypointContainer.Value == null)
            return Status.Failure;

        agent =
            npc.Value.GetComponent<NavMeshAgent>();

        animator =
            npc.Value.GetComponent<Animator>();

        player = PatrolPlayerVisibility.FindPlayer();

        points =
            waypointContainer.Value.GetComponentsInChildren<Transform>();

        if (agent == null || !agent.isOnNavMesh || points.Length < 2)
        {
            Debug.LogError("Patrol: NavMeshAgent must be on a NavMesh and have at least one waypoint.");
            return Status.Failure;
        }

        agent.isStopped = false;

        int targetIndex =
            Mathf.Clamp(currentWaypoint.Value + 1,
                        1,
                        points.Length - 1);

        agent.SetDestination(
            points[targetIndex].position);

        if (animator != null)
            animator.SetFloat(SpeedHash, agent.speed);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (agent == null || currentWaypoint == null || state == null)
            return Status.Failure;

        if (PatrolPlayerVisibility.ShouldStartCheering(npc.Value, player))
        {
            Debug.Log("Patrol detected the player; switching to CHEERS.", npc.Value);
            state.Value = PatrolState.Cheers;
            return Status.Success;
        }

        if (animator != null)
        {
            animator.SetFloat(
                SpeedHash,
                Mathf.Max(
                    agent.velocity.magnitude,
                    agent.desiredVelocity.magnitude
                ));
        }

        if (agent.pathPending)
            return Status.Running;

        if (agent.remainingDistance > 1f)
            return Status.Running;

        currentWaypoint.Value++;

        if (currentWaypoint.Value >= points.Length - 1)
        {
            currentWaypoint.Value = 0;
            state.Value = PatrolState.Wait;

            return Status.Success;
        }

        agent.SetDestination(
            points[currentWaypoint.Value + 1].position);

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

internal static class PatrolPlayerVisibility
{
    private const float SightRange = 5f;
    private static readonly RaycastHit[] RaycastHitBuffer =
        new RaycastHit[32];
    private static readonly HashSet<GameObject> NPCsAlreadyCheered =
        new HashSet<GameObject>();

    public static GameObject FindPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogWarning(
                "Patrol: No active GameObject with the Player tag was found."
            );
        }

        return player;
    }

    public static bool ShouldStartCheering(GameObject npc, GameObject player)
    {
        if (!CanSeePlayer(npc, player))
        {
            if (npc != null)
                NPCsAlreadyCheered.Remove(npc);

            return false;
        }

        return NPCsAlreadyCheered.Add(npc);
    }

    internal static bool CanSeePlayer(GameObject npc, GameObject player)
    {
        if (npc == null || player == null)
            return false;

        Collider playerCollider = player.GetComponentInChildren<Collider>();
        Vector3 targetPosition = playerCollider != null
            ? playerCollider.bounds.center
            : player.transform.position + Vector3.up;
        Vector3 eyePosition =
            npc.transform.position + Vector3.up * 1.5f;
        Vector3 toTarget = targetPosition - eyePosition;
        float distance = toTarget.magnitude;

        if (distance > SightRange)
        {
            return false;
        }

        if (distance <= Mathf.Epsilon)
            return true;

        int hitCount = Physics.RaycastNonAlloc(
            eyePosition,
            toTarget / distance,
            RaycastHitBuffer,
            distance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        Transform closestHit = null;
        float closestDistance = float.MaxValue;

        for (int i = 0; i < hitCount; i++)
        {
            RaycastHit hit = RaycastHitBuffer[i];
            if (hit.collider == null ||
                hit.transform == npc.transform ||
                hit.transform.IsChildOf(npc.transform))
            {
                continue;
            }

            if (hit.distance < closestDistance)
            {
                closestHit = hit.transform;
                closestDistance = hit.distance;
            }
        }

        return closestHit == null ||
            closestHit == player.transform ||
            closestHit.IsChildOf(player.transform);
    }
}

