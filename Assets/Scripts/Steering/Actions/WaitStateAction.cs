using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wait State Action", story: "makes [npc] wait for 5 seconds", category: "Action", id: "51fa4c71590654ee4d6fda432cb179f7")]
public partial class WaitStateAction : Action
{
    private BehaviorGraphAgent behaviorGraphAgent;

    private BlackboardVariable<PatrolState> state;
    private BlackboardVariable<GameObject> npc;

    private Animator animator;
    private NavMeshAgent agent;
    private GameObject player;

    private float timer;

    private static readonly int SpeedHash =
        Animator.StringToHash("Speed");

    protected override Status OnStart()
    {
        behaviorGraphAgent =
            GameObject.GetComponent<BehaviorGraphAgent>();

        if (behaviorGraphAgent == null ||
            behaviorGraphAgent.BlackboardReference == null ||
            !behaviorGraphAgent.BlackboardReference.GetVariable("Patrol", out state) ||
            !behaviorGraphAgent.BlackboardReference.GetVariable("NPC", out npc))
        {
            Debug.LogError("Wait: Required blackboard variables are missing.");
            return Status.Failure;
        }

        if (npc.Value == null)
        {
            Debug.LogError("Wait: NPC blackboard variable is not assigned.");
            return Status.Failure;
        }

        animator = npc.Value.GetComponent<Animator>();
        agent = npc.Value.GetComponent<NavMeshAgent>();
        player = PatrolPlayerVisibility.FindPlayer();

        if (agent != null && agent.isOnNavMesh)
            agent.isStopped = true;

        if (animator != null)
        {
            animator.SetFloat(SpeedHash, 0f);
        }

        timer = 5f;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (state == null || npc == null || npc.Value == null)
            return Status.Failure;

        if (PatrolPlayerVisibility.ShouldStartCheering(npc.Value, player))
        {
            Debug.Log("Wait detected the player; switching to CHEERS.", npc.Value);
            state.Value = PatrolState.Cheers;
            return Status.Success;
        }

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            state.Value = PatrolState.Patrol;

            return Status.Success;
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

