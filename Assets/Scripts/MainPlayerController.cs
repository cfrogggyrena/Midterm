using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(PlayerInput), typeof(Animator))]
public class MainPlayerController : MonoBehaviour
{
    private CharacterController characterController;
    private Animator animator;
    private UnityEngine.Vector2 move;
    private Vector3 horizontalVelocity;
    private float yVelocity;

    [SerializeField]
    private float speed = 5f;

    [SerializeField]
    private float rotationSpeed = 360f;

    [SerializeField, Min(0.01f)]
    private float acceleration = 30f;

    [SerializeField, Min(0.01f)]
    private float deceleration = 40f;

    [SerializeField]
    private Transform cameraTransform;

    [SerializeField]
    private float gravity = -9.81f;

    [SerializeField, Min(0.1f)]
    private float npcClickRayDistance = 250f;

    [SerializeField]
    private ParticleSystem npcDestroyedEffect;

    private static readonly int WalkAnimation = Animator.StringToHash("Walk");

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (CompareTag("Player"))
        {
            EnsureNpcClickTargets();
        }
    }

    private void OnMove(InputValue value)
    {
        if (CompareTag("Player"))
        {
            move = value.Get<UnityEngine.Vector2>();
        }
    }

    private void OnAttack(InputValue value)
    {
        if (!CompareTag("Player") ||
            !value.isPressed ||
            Mouse.current == null ||
            !Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        Camera rayCamera = cameraTransform != null
            ? cameraTransform.GetComponent<Camera>()
            : null;
        if (rayCamera == null)
        {
            rayCamera = Camera.main;
        }

        if (rayCamera == null)
        {
            Debug.LogWarning("Cannot click NPCs because no Main Camera was found.", this);
            return;
        }

        Ray ray = rayCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(
                ray,
                out RaycastHit hit,
                npcClickRayDistance,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore
            ))
        {
            NpcClickCounter counter =
                hit.collider.GetComponentInParent<NpcClickCounter>();
            if (counter != null)
            {
                counter.RegisterClick(npcDestroyedEffect);
            }
        }
    }

    private static void EnsureNpcClickTargets()
    {
        foreach (SteeringAgent agent in FindObjectsByType<SteeringAgent>())
        {
            EnsureNpcClickTarget(agent.gameObject);
        }

        foreach (NavMeshAgent agent in FindObjectsByType<NavMeshAgent>())
        {
            EnsureNpcClickTarget(agent.gameObject);
        }
    }

    private static void EnsureNpcClickTarget(GameObject npc)
    {
        if (npc.CompareTag("Player"))
        {
            return;
        }

        if (npc.GetComponent<NpcClickCounter>() == null)
        {
            npc.AddComponent<NpcClickCounter>();
        }

        if (npc.GetComponentInChildren<Collider>() == null)
        {
            CapsuleCollider clickCollider = npc.AddComponent<CapsuleCollider>();
            clickCollider.center = Vector3.up;
            clickCollider.height = 2f;
            clickCollider.radius = 0.5f;
        }
    }

    private void Update()
    {
        if (!CompareTag("Player"))
        {
            return;
        }

        Vector3 cameraForward = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized
            : Vector3.zero;
        Vector3 cameraRight = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized
            : Vector3.zero;

        if (cameraForward.sqrMagnitude < 0.001f)
        {
            cameraForward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        }
        if (cameraRight.sqrMagnitude < 0.001f)
        {
            cameraRight = Vector3.ProjectOnPlane(transform.right, Vector3.up).normalized;
        }

        Vector2 input = Vector2.ClampMagnitude(move, 1f);
        Vector3 desiredVelocity = cameraForward * input.y + cameraRight * input.x;
        desiredVelocity = Vector3.ClampMagnitude(desiredVelocity, 1f) * speed;

        float speedChange = input.sqrMagnitude > 0f ? acceleration : deceleration;
        horizontalVelocity = Vector3.MoveTowards(
            horizontalVelocity,
            desiredVelocity,
            speedChange * Time.deltaTime
        );

        if (Mathf.Abs(input.x) > 0.01f && horizontalVelocity.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(horizontalVelocity);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (characterController.isGrounded && yVelocity < 0)
        {
            yVelocity = -2f;
        }
        yVelocity += gravity * Time.deltaTime;

        Vector3 movement = horizontalVelocity;
        movement.y = yVelocity;
        characterController.Move(movement * Time.deltaTime);

        animator.SetBool(WalkAnimation, horizontalVelocity.sqrMagnitude > 0.01f);
    }
}