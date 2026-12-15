using System;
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

    private Transform[] points;

    private static readonly int SpeedHash =
        Animator.StringToHash("Speed");

    protected override Status OnStart()
    {
        behaviorGraphAgent =
            GameObject.GetComponent<BehaviorGraphAgent>();

        behaviorGraphAgent.BlackboardReference
            .GetVariable<GameObject>("NPC", out npc);

        behaviorGraphAgent.BlackboardReference
            .GetVariable<GameObject>("WaypointContainer", out waypointContainer);

        behaviorGraphAgent.BlackboardReference
            .GetVariable<int>("CurrentWaypoint", out currentWaypoint);

        behaviorGraphAgent.BlackboardReference
            .GetVariable<PatrolState>("Patrol", out state);

        if (npc == null || npc.Value == null)
            return Status.Failure;

        if (waypointContainer == null || waypointContainer.Value == null)
            return Status.Failure;

        agent =
            npc.Value.GetComponent<NavMeshAgent>();

        animator =
            npc.Value.GetComponent<Animator>();

        points =
            waypointContainer.Value.GetComponentsInChildren<Transform>();

        if (points.Length < 2)
            return Status.Failure;

        int targetIndex =
            Mathf.Clamp(currentWaypoint.Value + 1,
                        1,
                        points.Length - 1);

        agent.SetDestination(
            points[targetIndex].position);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (agent == null)
            return Status.Failure;

        if (animator != null)
        {
            animator.SetFloat(
                SpeedHash,
                agent.velocity.magnitude);
        }

        if (agent.pathPending)
            return Status.Running;

        if (agent.remainingDistance > 1f)
            return Status.Running;

        currentWaypoint.Value++;

        if (currentWaypoint.Value >= points.Length - 1)
        {
            currentWaypoint.Value = 0;

            //debug timeeee *cries*
            Debug.Log("Switching to WAIT");
            Debug.Log(state == null);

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

