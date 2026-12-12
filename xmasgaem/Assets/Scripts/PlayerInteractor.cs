using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float interactDistance = 2.5f;
    [SerializeField] private Key interactKey = Key.E;

    private Interactable currentTarget;

    private void Awake()
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void OnDisable()
    {
        SetTarget(null);
    }

    private void Update()
    {
        SetTarget(FindTarget());

        if (currentTarget != null && Keyboard.current != null && Keyboard.current[interactKey].wasPressedThisFrame)
            currentTarget.Interact();
    }

    private Interactable FindTarget()
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, interactDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return null;

        // Disabled interactables (e.g. opened gifts) are ignored.
        Interactable interactable = hit.collider.GetComponentInParent<Interactable>();
        return interactable != null && interactable.enabled ? interactable : null;
    }

    private void SetTarget(Interactable target)
    {
        if (target == currentTarget) return;

        if (currentTarget != null)
            currentTarget.SetFocused(false);

        currentTarget = target;

        if (currentTarget != null)
            currentTarget.SetFocused(true);
    }
}
