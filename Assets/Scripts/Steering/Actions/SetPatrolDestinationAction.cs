using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set Patrol Destination", story: "sets the destination of the patrol pattern", category: "Action", id: "8bbb5dddf8ae4732a6587ef5aed0d843")]
public partial class SetPatrolDestinationAction : Action
{
    private NPCController npcController;
    private List<GameObject> waypoints;
    private BlackboardVariable<int> currentWaypoint;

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
                out BlackboardVariable<List<GameObject>> waypointVariable
            ) ||
            !behaviorGraphAgent.BlackboardReference.GetVariable(
                "CurrentWaypoint",
                out currentWaypoint
            ))
        {
            Debug.LogError("Set Patrol Destination: Required blackboard variables are missing.");
            return Status.Failure;
        }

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
                "Set Patrol Destination: NPC must have a NavMeshAgent and at least four assigned waypoints."
            );
            return Status.Failure;
        }

        currentWaypoint.Value =
            (currentWaypoint.Value % waypoints.Count + waypoints.Count) %
            waypoints.Count;
        npcController.Agent.isStopped = false;
        npcController.Agent.SetDestination(
            waypoints[currentWaypoint.Value].transform.position
        );

        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

