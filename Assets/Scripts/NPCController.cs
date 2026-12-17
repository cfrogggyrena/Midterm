using UnityEngine;
using UnityEngine.AI;
using Unity.Behavior;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class NPCController : MonoBehaviour
{
    public NavMeshAgent Agent { get; private set; }
    public Animator Animator { get; private set; }

    [SerializeField]
    private float turnSpeed = 8f;

    private void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();
        Animator = GetComponent<Animator>();

        Agent.updatePosition = false;
        Agent.updateRotation = false;
    }

    private void Update()
    {
        if (Agent.isStopped)
        {
            Animator.SetFloat("Speed", 0f);
            return;
        }

        Vector3 velocity = Agent.desiredVelocity;

        Animator.SetFloat("Speed", velocity.magnitude);

        if (velocity.sqrMagnitude > 0.01f)
        {
            Quaternion target =
                Quaternion.LookRotation(velocity);

            transform.rotation =
                Quaternion.Slerp(
                    transform.rotation,
                    target,
                    turnSpeed * Time.deltaTime);
        }
    }

    private void OnAnimatorMove()
    {
        if (Agent.isStopped)
        {
            Agent.nextPosition = transform.position;
            return;
        }

        transform.position =
            Animator.rootPosition;

        Agent.nextPosition =
            transform.position;
    }
}