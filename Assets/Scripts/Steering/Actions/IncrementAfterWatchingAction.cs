using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Increment After Watching", story: "increments counter if it sees main player", category: "Action", id: "f6690f60c7cfa8f000ee20f82ee457d8")]
public partial class IncrementAfterWatchingAction : Action
{
    private NPCController npcController;
    private GameObject player;
    private bool hasSeenPlayer;
    private bool wasSeeingPlayer;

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
            controllerVariable == null ||
            controllerVariable.Value == null)
        {
            Debug.LogError(
                "Increment After Watching: NPCController blackboard variable is missing."
            );
            return Status.Failure;
        }

        npcController = controllerVariable.Value;
        player = PatrolPlayerVisibility.FindPlayer();
        if (player == null || npcController.Agent == null)
        {
            return Status.Failure;
        }

        if (hasSeenPlayer && !wasSeeingPlayer)
        {
            PatrolWatchStats.RecordWatch();
        }

        hasSeenPlayer = true;
        wasSeeingPlayer = true;
        npcController.Agent.isStopped = true;
        npcController.Animator.SetFloat("Speed", 0f);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (npcController == null ||
            npcController.Agent == null ||
            !npcController.Agent.isOnNavMesh)
        {
            return Status.Failure;
        }

        if (PatrolPlayerVisibility.CanSeePlayer(
                npcController.gameObject,
                player
            ))
        {
            npcController.Animator.SetFloat("Speed", 0f);
            return Status.Running;
        }

        wasSeeingPlayer = false;
        npcController.Agent.isStopped = false;
        return Status.Failure;
    }

    protected override void OnEnd()
    {
    }
}

internal static class PatrolWatchStats
{
    private const string PlayerPrefsKey = "NPCWatchCount";
    private static int totalWatches;

    public static event System.Action<int> CountChanged;

    public static int TotalWatches => totalWatches;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Load()
    {
        totalWatches = PlayerPrefs.GetInt(PlayerPrefsKey, 0);
        CountChanged = null;
    }

    public static void RecordWatch()
    {
        totalWatches++;
        PlayerPrefs.SetInt(PlayerPrefsKey, totalWatches);
        PlayerPrefs.Save();
        CountChanged?.Invoke(totalWatches);
    }

    public static void Reset()
    {
        totalWatches = 0;
        PlayerPrefs.SetInt(PlayerPrefsKey, totalWatches);
        PlayerPrefs.Save();
        CountChanged?.Invoke(totalWatches);
    }
}

