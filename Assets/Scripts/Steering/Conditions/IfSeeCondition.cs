using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IfSeeCondition", story: "the condition for incrementing counter", category: "Conditions", id: "22bf9db1269b0341f4baf7e8d8fc9e1e")]
public partial class IfSeeCondition : Condition
{
    private NPCController npcController;
    private GameObject player;

    public override bool IsTrue()
    {
        if (npcController == null || player == null)
        {
            return false;
        }

        return PatrolPlayerVisibility.CanSeePlayer(
            npcController.gameObject,
            player
        );
    }

    public override void OnStart()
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
                "IfSeeCondition: NPCController blackboard variable is missing."
            );
            npcController = null;
            return;
        }

        npcController = controllerVariable.Value;
        player = PatrolPlayerVisibility.FindPlayer();
    }

    public override void OnEnd()
    {
    }
}
