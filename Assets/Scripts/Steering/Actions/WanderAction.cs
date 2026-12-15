using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WanderAction", story: "Npc wanders around until its too far from point", category: "Action", id: "e6a70afbd19c4bd666863f6c53adcb43")]


public partial class WanderAction : Action
{

    [SerializeReference]
    public BlackboardVariable<GameObject> Self;

    [SerializeReference]
    public BlackboardVariable<GameObject> WanderCentre;

    [SerializeReference]
    public BlackboardVariable<float> MaxWanderDistance;

    [SerializeReference]
    public BlackboardVariable<Steering_States> Steering_State;

    private WanderBehaviour wanderBehaviour;
    private SeekBehaviour seekBehaviour;
    private SteeringAgent steeringAgent;


    protected override Status OnStart()
    {
        BehaviorGraphAgent behaviorGraphAgent =
            GameObject.GetComponent<BehaviorGraphAgent>();

        if (behaviorGraphAgent == null ||
            !behaviorGraphAgent.GetVariable("Self", out Self) ||
            !behaviorGraphAgent.GetVariable("WanderCentre", out WanderCentre) ||
            !behaviorGraphAgent.GetVariable("MaxWanderDistance", out MaxWanderDistance) ||
            !behaviorGraphAgent.GetVariable("Steering_State", out Steering_State))
        {
            Debug.LogError("Wander: Required blackboard variables are missing.");
            return Status.Failure;
        }

        if (Self.Value == null || WanderCentre.Value == null)
        {
            Debug.LogError("Wander: Self or WanderCentre is missing.");
            return Status.Failure;
        }

        steeringAgent = Self.Value.GetComponent<SteeringAgent>();

        wanderBehaviour = Self.Value.GetComponent<WanderBehaviour>();

        // Find the standalone Seek component, not the inherited
        // SeekBehaviour portion of WanderBehaviour.
        SeekBehaviour[] behaviours =
            Self.Value.GetComponents<SeekBehaviour>();

        seekBehaviour = null;

        foreach (SeekBehaviour behaviour in behaviours)
        {
            if (behaviour.GetType() == typeof(SeekBehaviour))
            {
                seekBehaviour = behaviour;
                break;
            }
        }

        if (steeringAgent == null ||
            wanderBehaviour == null ||
            seekBehaviour == null)
        {
            Debug.LogError("Wander: Missing steering components.");
            return Status.Failure;
        }

        wanderBehaviour.enabled = true;
        seekBehaviour.enabled = false;

        steeringAgent.reachedGoal = false;
        Steering_State.Value = Steering_States.Wander;

        Debug.Log("NPC State: WANDER");

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Self.Value == null || WanderCentre.Value == null)
            return Status.Failure;

        Vector3 difference =
            Self.Value.transform.position -
            WanderCentre.Value.transform.position;

        difference.y = 0f;

        float distance = difference.magnitude;

        if (distance > MaxWanderDistance.Value)
        {
            Steering_State.Value = Steering_States.Seek;

            Debug.Log("NPC wandered too far. Switching to SEEK.");

            return Status.Success;
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
        if (wanderBehaviour != null)
            wanderBehaviour.enabled = false;
    }
}

