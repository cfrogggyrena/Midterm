using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CheerStateAction", story: "cheers when it sees player", category: "Action", id: "d306d291d9ebc08fb7cbe957a46d6292")]
public partial class CheerStateAction : Action
{
    private static readonly int CheerTriggerHash =
        Animator.StringToHash("Cheer");
    private static readonly int SpeedHash =
        Animator.StringToHash("Speed");
    private static readonly int CheerStateHash =
        Animator.StringToHash("Cheer");
    private static readonly int LocomotionStateHash =
        Animator.StringToHash("Locomotion");

    private BehaviorGraphAgent behaviorGraphAgent;
    private BlackboardVariable<GameObject> npc;
    private BlackboardVariable<PatrolState> state;
    private NavMeshAgent agent;
    private Animator animator;
    private bool cheerStateEntered;

    protected override Status OnStart()
    {
        behaviorGraphAgent =
            GameObject.GetComponent<BehaviorGraphAgent>();

        if (behaviorGraphAgent == null ||
            behaviorGraphAgent.BlackboardReference == null ||
            !behaviorGraphAgent.BlackboardReference.GetVariable("NPC", out npc) ||
            !behaviorGraphAgent.BlackboardReference.GetVariable("Patrol", out state))
        {
            Debug.LogError("Cheer: Required blackboard variables are missing.");
            return Status.Failure;
        }

        if (npc.Value == null)
        {
            Debug.LogError("Cheer: NPC blackboard variable is not assigned.");
            return Status.Failure;
        }

        agent = npc.Value.GetComponent<NavMeshAgent>();
        animator = npc.Value.GetComponent<Animator>();

        if (agent == null || !agent.isOnNavMesh || animator == null)
        {
            Debug.LogError(
                "Cheer: NPC needs an active NavMeshAgent and Animator on the NavMesh."
            );
            return Status.Failure;
        }

        if (!HasCheerTrigger())
        {
            Debug.LogError(
                "Cheer: Animator Controller must contain a Trigger parameter named 'Cheer'.",
                animator
            );
            return Status.Failure;
        }

        agent.isStopped = true;
        cheerStateEntered = false;
        animator.SetFloat(SpeedHash, 0f);
        animator.ResetTrigger(CheerTriggerHash);
        animator.SetTrigger(CheerTriggerHash);
        state.Value = PatrolState.Cheers;
        Debug.Log("Cheer state started; Animator trigger 'Cheer' sent.", animator);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (animator == null || state == null)
            return Status.Failure;

        AnimatorStateInfo currentState =
            animator.GetCurrentAnimatorStateInfo(0);
        bool isTransitioning = animator.IsInTransition(0);
        bool currentIsCheer = currentState.shortNameHash == CheerStateHash;
        bool nextIsCheer = isTransitioning &&
            animator.GetNextAnimatorStateInfo(0).shortNameHash == CheerStateHash;

        cheerStateEntered |= currentIsCheer || nextIsCheer;
        if (!cheerStateEntered || nextIsCheer)
            return Status.Running;

        if (currentIsCheer && currentState.normalizedTime < 1f)
            return Status.Running;

        state.Value = PatrolState.Patrol;
        return Status.Success;

    }

    protected override void OnEnd()
    {
        if (agent != null)
        {
            if (agent.isOnNavMesh)
                agent.isStopped = false;
            else
                Debug.LogError("Cheer ended, but the NPC NavMeshAgent is no longer on a NavMesh.", agent);
        }

        if (animator != null)
        {
            animator.ResetTrigger(CheerTriggerHash);
            animator.SetFloat(
                SpeedHash,
                agent != null ? Mathf.Max(agent.speed, 0.1f) : 1f
            );
            animator.CrossFadeInFixedTime(
                LocomotionStateHash,
                0.05f,
                0
            );
        }
    }

    private bool HasCheerTrigger()
    {
        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.nameHash == CheerTriggerHash &&
                parameter.type == AnimatorControllerParameterType.Trigger)
            {
                return true;
            }
        }

        return false;
    }
}

