using UnityEngine;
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

    private static readonly int WalkAnimation = Animator.StringToHash("Walk");

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    private void OnMove(InputValue value)
    {
        if (CompareTag("Player"))
        {
            move = value.Get<UnityEngine.Vector2>();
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