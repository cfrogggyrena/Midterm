using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Move To Waypoint", story: "moves to a sepcific waypoint", category: "Action", id: "06a5a17cabf394519876b1dd9c468cf4")]
public partial class MoveToWaypointAction : Action
{
    private NPCController npcController;
    private System.Collections.Generic.List<GameObject> waypoints;
    private BlackboardVariable<int> currentWaypoint;
    private BlackboardVariable<bool> isWaiting;

    protected override Status OnStart()
    {
        BehaviorGraphAgent behaviorGraphAgent =
            GameObject.GetComponent<BehaviorGraphAgent>();
        if (behaviorGraphAgent == null ||
            behaviorGraphAgent.BlackboardReference == null ||
            !behaviorGraphAgent.BlackboardReference.GetVariable(
                "NPCController",
                out BlackboardVariable<NPCController> controllerVariable
            ) ||
            !behaviorGraphAgent.BlackboardReference.GetVariable(
                "Waypoints",
                out BlackboardVariable<System.Collections.Generic.List<GameObject>> waypointVariable
            ) ||
            !behaviorGraphAgent.BlackboardReference.GetVariable(
                "CurrentWaypoint",
                out currentWaypoint
            ))
        {
            Debug.LogError("Move To Waypoint: Required blackboard variables are missing.");
            return Status.Failure;
        }

        behaviorGraphAgent.BlackboardReference.GetVariable(
            "IsWaiting",
            out isWaiting
        );

        npcController = controllerVariable.Value;
        waypoints = waypointVariable.Value;
        if (npcController == null ||
            npcController.Agent == null ||
            !npcController.Agent.isOnNavMesh ||
            waypoints == null ||
            waypoints.Count < 4 ||
            waypoints.Exists(waypoint => waypoint == null))
        {
            Debug.LogError(
                "Move To Waypoint: NPC must have a NavMeshAgent and at least four assigned waypoints."
            );
            return Status.Failure;
        }

        currentWaypoint.Value =
            (currentWaypoint.Value % waypoints.Count + waypoints.Count) %
            waypoints.Count;

        NavMeshAgent agent = npcController.Agent;
        agent.isStopped = false;
        if (!agent.hasPath ||
            Vector3.Distance(agent.destination, waypoints[currentWaypoint.Value].transform.position) > 0.1f)
        {
            agent.SetDestination(
                waypoints[currentWaypoint.Value].transform.position
            );
        }

        if (isWaiting != null)
        {
            isWaiting.Value = false;
        }

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        NavMeshAgent agent = npcController.Agent;
        if (agent.pathPending)
            return Status.Running;

        if (!agent.hasPath || agent.pathStatus == NavMeshPathStatus.PathInvalid)
        {
            return Status.Failure;
        }

        if (agent.remainingDistance <= agent.stoppingDistance + 0.2f)
        {
            currentWaypoint.Value =
                (currentWaypoint.Value + 1) % waypoints.Count;
            if (isWaiting != null)
            {
                isWaiting.Value = false;
            }

            agent.SetDestination(
                waypoints[currentWaypoint.Value].transform.position
            );
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

