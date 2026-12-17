using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LineRenderer))]
public sealed class NpcLaserSight : MonoBehaviour
{
    [SerializeField] private Camera aimCamera;
    [SerializeField] private Transform beamOrigin;
    [SerializeField, Min(0.1f)] private float maxDistance = 250f;

    private LineRenderer beam;

    private void Awake()
    {
        beam = GetComponent<LineRenderer>();
        beam.positionCount = 2;
        beam.useWorldSpace = true;
        beam.enabled = false;

        if (aimCamera == null)
            aimCamera = Camera.main;

        if (beamOrigin == null && aimCamera != null)
            beamOrigin = aimCamera.transform;
    }

    private void Update()
    {
        if (aimCamera == null ||
            Mouse.current == null ||
            !Mouse.current.leftButton.isPressed)
        {
            beam.enabled = false;
            return;
        }

        Ray ray = aimCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (!Physics.Raycast(
                ray,
                out RaycastHit hit,
                maxDistance,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore
            ) ||
            hit.collider.GetComponentInParent<NpcClickCounter>() == null)
        {
            beam.enabled = false;
            return;
        }

        beam.enabled = true;
        beam.SetPosition(0, beamOrigin != null ? beamOrigin.position : ray.origin);
        beam.SetPosition(1, hit.point);
    }
}