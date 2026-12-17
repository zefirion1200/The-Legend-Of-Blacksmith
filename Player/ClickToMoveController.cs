using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

/// <summary>
/// Showcase excerpt of click-to-move behavior from PlayerMovement.
/// Requires a NavMeshAgent and colliders tagged/layered as Floor.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class ClickToMoveController : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private bool movementEnabled = true;
    [SerializeField] private LayerMask floorMask = ~0;

    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    private void Update()
    {
        if (!movementEnabled || !Input.GetMouseButtonDown(0))
            return;

        if (IsPointerOverUI())
            return;

        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, floorMask))
        {
            if (hit.collider.CompareTag("Floor") ||
                hit.collider.gameObject.name.Contains("Floor") ||
                hit.collider.gameObject.layer == LayerMask.NameToLayer("Floor"))
            {
                MoveToPosition(hit.point);
            }
        }
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null &&
               EventSystem.current.IsPointerOverGameObject();
    }

    public void MoveToPosition(Vector3 position)
    {
        if (agent != null && agent.isActiveAndEnabled)
            agent.SetDestination(position);
    }

    public void StopMovement()
    {
        if (agent != null && agent.isActiveAndEnabled)
            agent.ResetPath();
    }
}
