using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Seek Action", story: "once wander too far npc seeks point", category: "Action", id: "98f9505d712f2e97cd8b06842245e888")]
public partial class SeekAction : Action
{

    [SerializeReference]
    public BlackboardVariable<GameObject> Self;

    [SerializeReference]
    public BlackboardVariable<GameObject> WanderCentre;

    [SerializeReference]
    public BlackboardVariable<float> ArrivalRadius;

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
            !behaviorGraphAgent.GetVariable("ArrivalRadius", out ArrivalRadius) ||
            !behaviorGraphAgent.GetVariable("Steering_State", out Steering_State))
        {
            Debug.LogError("Seek: Required blackboard variables are missing.");
            return Status.Failure;
        }

        if (Self.Value == null || WanderCentre.Value == null)
        {
            Debug.LogError("Seek: Self or WanderCentre is missing.");
            return Status.Failure;
        }

        steeringAgent = Self.Value.GetComponent<SteeringAgent>();

        wanderBehaviour = Self.Value.GetComponent<WanderBehaviour>();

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
            Debug.LogError("Seek: Missing steering components.");
            return Status.Failure;
        }

        wanderBehaviour.enabled = false;
        seekBehaviour.enabled = true;

        seekBehaviour.target = WanderCentre.Value.transform.position;
        seekBehaviour.arrivalRadius = ArrivalRadius.Value;

        steeringAgent.reachedGoal = false;
        Steering_State.Value = Steering_States.Seek;

        Debug.Log("NPC State: SEEK");

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Self.Value == null || WanderCentre.Value == null)
            return Status.Failure;

        seekBehaviour.target = WanderCentre.Value.transform.position;

        Vector3 difference =
            Self.Value.transform.position -
            WanderCentre.Value.transform.position;

        difference.y = 0f;

        float distance = difference.magnitude;

        if (distance <= ArrivalRadius.Value)
        {
            Steering_State.Value = Steering_States.Wander;

            Debug.Log("NPC reached WanderCentre. Switching to WANDER.");

            return Status.Success;
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
        if (seekBehaviour != null)
            seekBehaviour.enabled = false;
    }
}

