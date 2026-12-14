using UnityEngine;
using System.Collections.Generic;
using System;
using System.Diagnostics;


[RequireComponent(typeof(CharacterController))]
public class SteeringAgent : MonoBehaviour
{
    public float mass = 1.0f;
    public float maxSpeed = 1.0f;
    public float maxForce = 10.0f;

    [Header("Obstacle Avoidance")]
    public LayerMask obstacleLayers;
    [Min(0.1f)] public float obstacleDetectionDistance = 2.5f;
    [Min(0.05f)] public float obstacleProbeRadius = 0.35f;
    [Range(15f, 80f)] public float obstacleSideProbeAngle = 45f;
    [Min(0f)] public float obstacleAvoidanceWeight = 2f;

    public Vector3 velocity = Vector3.zero;

    private List<SteeringBehaviourBase> steeringBehaviours = new List<SteeringBehaviourBase>();
    private readonly RaycastHit[] obstacleHitBuffer = new RaycastHit[16];
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float angularDampeningTime = 5.0f;
    public float deadZone = 10.0f;

    public bool reachedGoal = false;

    public bool disable_Y_Velocity = true;
    public bool useRootMotion = true;
    public bool useGravity = true;

    private Animator animator; 
    private CharacterController characterController;

    void Start()
    {
        animator = GetComponent<Animator>();

        if(animator == null)
        {
            useRootMotion = false;
        }
        characterController = GetComponent<CharacterController>();

        steeringBehaviours.AddRange(GetComponentsInChildren<SteeringBehaviourBase>());
        foreach(SteeringBehaviourBase behaviour in steeringBehaviours)
        {
            behaviour.steeringAgent = this;
        }
    }

    private Vector3 CalculateSteeringForce()
    {
        Vector3 totalForce = Vector3.zero;
        foreach(SteeringBehaviourBase behaviour in steeringBehaviours)
        {
            if (behaviour.enabled)
            {
                totalForce = totalForce + (behaviour.CalculateForce() * behaviour.weight);
                totalForce = Vector3.ClampMagnitude(totalForce, maxForce);
            }
        }
        return ApplyObstacleAvoidance(totalForce);
    }

    private Vector3 ApplyObstacleAvoidance(Vector3 steeringForce)
    {
        if (obstacleLayers.value == 0 || characterController == null)
        {
            return steeringForce;
        }

        Vector3 heading = velocity + steeringForce;
        heading.y = 0f;
        if (heading.sqrMagnitude < 0.0001f)
        {
            heading = transform.forward;
            heading.y = 0f;
        }

        if (heading.sqrMagnitude < 0.0001f)
        {
            return steeringForce;
        }

        heading.Normalize();
        Vector3 origin = transform.TransformPoint(characterController.center);
        float detectionDistance = Mathf.Max(obstacleDetectionDistance, 0.1f);
        float probeRadius = Mathf.Max(
            obstacleProbeRadius,
            characterController.radius
        );

        if (!TryGetObstacleHit(
                origin,
                heading,
                detectionDistance,
                probeRadius,
                out RaycastHit frontHit
            ))
        {
            return steeringForce;
        }

        float sideAngle = Mathf.Clamp(obstacleSideProbeAngle, 15f, 80f);
        Vector3 leftDirection = Quaternion.AngleAxis(-sideAngle, Vector3.up) * heading;
        Vector3 rightDirection = Quaternion.AngleAxis(sideAngle, Vector3.up) * heading;
        float leftClearance = GetObstacleClearance(
            origin,
            leftDirection,
            detectionDistance,
            probeRadius
        );
        float rightClearance = GetObstacleClearance(
            origin,
            rightDirection,
            detectionDistance,
            probeRadius
        );
        Vector3 detourDirection = leftClearance >= rightClearance
            ? leftDirection
            : rightDirection;

        float urgency = 1f - frontHit.distance / detectionDistance;
        Vector3 desiredVelocity = detourDirection * maxSpeed;
        Vector3 avoidanceForce = (desiredVelocity - velocity) *
            (urgency * obstacleAvoidanceWeight);

        return Vector3.ClampMagnitude(steeringForce + avoidanceForce, maxForce);
    }

    private float GetObstacleClearance(
        Vector3 origin,
        Vector3 direction,
        float distance,
        float radius
    )
    {
        return TryGetObstacleHit(origin, direction, distance, radius, out RaycastHit hit)
            ? hit.distance
            : distance;
    }

    private bool TryGetObstacleHit(
        Vector3 origin,
        Vector3 direction,
        float distance,
        float radius,
        out RaycastHit closestHit
    )
    {
        int hitCount = Physics.SphereCastNonAlloc(
            origin,
            radius,
            direction,
            obstacleHitBuffer,
            distance,
            obstacleLayers,
            QueryTriggerInteraction.Ignore
        );

        closestHit = default;
        float closestDistance = float.MaxValue;
        bool foundHit = false;

        for (int i = 0; i < hitCount; i++)
        {
            RaycastHit hit = obstacleHitBuffer[i];
            if (hit.collider == null || hit.collider.transform.IsChildOf(transform))
            {
                continue;
            }

            if (hit.distance < closestDistance)
            {
                closestHit = hit;
                closestDistance = hit.distance;
                foundHit = true;
            }
        }

        return foundHit;
    }

    // Update is called once per frame
    void Update()
    {
        //Calculate steering force from all behaviours
        Vector3 steeringForce = CalculateSteeringForce();
        if (disable_Y_Velocity)
        {
            steeringForce.y = 0.0f;
        }

        if (reachedGoal == true)
        {
            velocity = Vector3.zero;
            if(animator != null)
            {
                animator.SetFloat("Speed", 0.0f);
            }
        }
        else
        {
            //Get acceleration
            Vector3 acceleration = steeringForce / mass;

            //Update velocity
            velocity = velocity + (acceleration * Time.deltaTime);


            //ensure velocity does not exceed max speed
            velocity = Vector3.ClampMagnitude(velocity, maxSpeed);
 

            float speed = velocity.magnitude;
            if (animator != null)
            {
                animator.SetFloat("Speed", speed);
            }


            if (useRootMotion == false)
            {
                if (characterController != null)
                {
                    //characterController.Move(velocity * Time.deltaTime);
                    CollisionFlags flags = characterController.Move(velocity * Time.deltaTime);

                    UnityEngine.Debug.Log(flags);
                }
                else
                {
                    transform.position += (velocity * Time.deltaTime);
                }

                if (useGravity == true)
                {
                    characterController.Move(Physics.gravity * Time.deltaTime);
                }
            }

            //// TEMP TEST
            //transform.position += velocity * Time.deltaTime;

            if (velocity.magnitude > 0.25f)
            {
                Vector3 vector3 = new Vector3(velocity.x, 0.0f, velocity.z);
                float angle = Vector3.Angle(transform.forward, vector3);

                if (Math.Abs(angle) <= deadZone)
                {
                    transform.LookAt(transform.position + vector3);
                }
                else
                {
                    transform.rotation = Quaternion.Slerp(transform.rotation,
                        Quaternion.LookRotation(vector3),
                        Time.deltaTime * angularDampeningTime);
                }
            }
            
            
        }

    }

    private void OnAnimatorMove()
    {

        if (Time.deltaTime > 0.0f && useRootMotion == true)
        {
            Vector3 animationVelocity = animator.deltaPosition / Time.deltaTime;
            if (characterController != null)
            {
                characterController.Move((transform.forward * animationVelocity.magnitude) * Time.deltaTime);
            }
            else
            {
                transform.position += (transform.forward * animationVelocity.magnitude) * Time.deltaTime;
            }

            if (useGravity == true)
            {
                characterController.Move(Physics.gravity * Time.deltaTime);
            }
        }
    }

}
