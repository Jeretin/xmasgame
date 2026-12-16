using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// Place on an empty child of the player camera. Its position and rotation are where a held gift floats.
public class GiftHolder : MonoBehaviour
{
    [SerializeField] private float moveDuration = 0.35f;
    [Tooltip("Extra lift above a claim slot, in case part of a model still sinks into the surface.")]
    [SerializeField] private float surfaceOffset = 0.005f;

    [Header("Rotating Content")]
    [Tooltip("Degrees per pixel of mouse drag.")]
    [SerializeField] private float rotateSpeed = 0.4f;
    [Tooltip("How quickly the spin stops after letting go. 0 = keeps spinning, high = stops at once.")]
    [SerializeField] private float spinDamping = 6f;

    private Transform heldGift;
    private Vector3 homePosition;
    private Quaternion homeRotation;
    private Vector3 releasePosition;
    private Quaternion releaseRotation;
    private Collider[] colliders;
    private Rigidbody heldRigidbody;
    private bool rigidbodyWasKinematic;

    private Coroutine moveRoutine;
    private bool isReturning;

    private bool canRotate;
    private bool hasRotatedThisDrag;
    private bool isDragging;
    private Vector2 spinVelocity;
    private Renderer[] heldRenderers;
    private Transform viewTransform;

    // Raised once per drag, when the player actually turns the held object.
    public event Action Rotated;

    private void Awake()
    {
        viewTransform = Camera.main != null ? Camera.main.transform : transform;
    }

    public void Hold(Gift gift)
    {
        // A previous gift may still be on its way down; put it in place right away.
        FinishReturnImmediately();

        StopRotating();
        heldGift = gift.transform;
        homePosition = heldGift.position;
        homeRotation = heldGift.rotation;

        SetPhysicsEnabled(false);
        StartMove(transform.position, transform.rotation, null);
    }

    // Replaces the held object, e.g. the package with the content that came out of it.
    // The new object stays where it is; releasing it later moves it as usual.
    public void SwapHeld(Transform newHeld)
    {
        if (heldGift == null || isReturning) return;

        // The move into the hand must not continue with the new object.
        if (moveRoutine != null)
        {
            StopCoroutine(moveRoutine);
            moveRoutine = null;
        }

        heldGift = newHeld;
        SetPhysicsEnabled(false);
    }

    // Lets the player turn the held object by dragging. Meant for opened content only, not the package.
    // Turned off again automatically when the object is put down or another gift is picked up.
    public void SetRotatable(bool rotatable)
    {
        if (!rotatable || heldGift == null || isReturning)
        {
            StopRotating();
            return;
        }

        heldRenderers = heldGift.GetComponentsInChildren<Renderer>();
        canRotate = true;
    }

    // Puts the gift back where it was picked up.
    public void Release()
    {
        ReleaseTo(homePosition, homeRotation);
    }

    // Puts the gift down on a surface, e.g. a claim slot placed on a shelf.
    // The slot marks where the bottom of the object goes, not its center.
    // restingRotation is the object's own rotation on top of the slot's, e.g. to keep a bottle upright.
    // placeBottomOnSlot off: the pivot goes exactly to the slot, as the slot was placed by hand.
    public void ReleaseTo(Transform target, Quaternion restingRotation, bool placeBottomOnSlot = true)
    {
        if (heldGift == null) return;

        Quaternion rotation = target.rotation * restingRotation;
        Vector3 position = target.position;

        if (placeBottomOnSlot)
            position += Vector3.up * (PivotHeightAboveBottom(rotation) + surfaceOffset);

        ReleaseTo(position, rotation);
    }

    // How far the pivot is above the lowest point of the object when it is turned to the given rotation.
    private float PivotHeightAboveBottom(Quaternion rotation)
    {
        Renderer[] renderers = heldGift.GetComponentsInChildren<Renderer>();
        Quaternion originalRotation = heldGift.rotation;

        // Bounds are in world space, so measure in the rotation the object will land in.
        heldGift.rotation = rotation;

        bool found = false;
        float lowest = 0f;
        foreach (Renderer renderer in renderers)
        {
            if (!renderer.enabled || renderer is ParticleSystemRenderer) continue;

            float bottom = renderer.bounds.min.y;
            lowest = found ? Mathf.Min(lowest, bottom) : bottom;
            found = true;
        }

        float height = found ? heldGift.position.y - lowest : 0f;
        heldGift.rotation = originalRotation;
        return height;
    }

    private void ReleaseTo(Vector3 position, Quaternion rotation)
    {
        if (heldGift == null || isReturning) return;

        StopRotating();
        releasePosition = position;
        releaseRotation = rotation;
        isReturning = true;
        StartMove(releasePosition, releaseRotation, FinishReturn);
    }

    private void Update()
    {
        if (!canRotate || heldGift == null || Mouse.current == null) return;

        Mouse mouse = Mouse.current;

        // A drag must not start on top of a button, so the UI keeps working.
        if (mouse.leftButton.wasPressedThisFrame)
        {
            isDragging = EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject();
            hasRotatedThisDrag = false;
        }
        else if (!mouse.leftButton.isPressed)
        {
            isDragging = false;
        }

        float deltaTime = Mathf.Max(Time.deltaTime, 0.0001f);
        Vector2 angles;

        if (isDragging)
        {
            angles = mouse.delta.ReadValue() * rotateSpeed;
            spinVelocity = angles / deltaTime;

            // A plain click without moving does not count as turning.
            if (!hasRotatedThisDrag && angles != Vector2.zero)
            {
                hasRotatedThisDrag = true;
                Rotated?.Invoke();
            }
        }
        else
        {
            if (spinVelocity.sqrMagnitude < 0.01f) return;

            spinVelocity *= Mathf.Exp(-spinDamping * deltaTime);
            angles = spinVelocity * deltaTime;
        }

        // Turn around the camera's axes so a drag always feels the same, whatever the object's current angle.
        // Around the visible center, because a model's pivot is often at its bottom.
        Vector3 center = VisualCenter();
        heldGift.RotateAround(center, viewTransform.up, -angles.x);
        heldGift.RotateAround(center, viewTransform.right, angles.y);
    }

    private Vector3 VisualCenter()
    {
        bool found = false;
        Bounds bounds = default;

        foreach (Renderer renderer in heldRenderers)
        {
            if (renderer == null || !renderer.enabled || renderer is ParticleSystemRenderer) continue;

            if (found)
                bounds.Encapsulate(renderer.bounds);
            else
                bounds = renderer.bounds;
            found = true;
        }

        return found ? bounds.center : heldGift.position;
    }

    private void StopRotating()
    {
        canRotate = false;
        isDragging = false;
        spinVelocity = Vector2.zero;
        heldRenderers = null;
    }

    private void StartMove(Vector3 targetPosition, Quaternion targetRotation, Action onDone)
    {
        if (moveRoutine != null)
            StopCoroutine(moveRoutine);

        moveRoutine = StartCoroutine(Move(targetPosition, targetRotation, onDone));
    }

    private IEnumerator Move(Vector3 targetPosition, Quaternion targetRotation, Action onDone)
    {
        Vector3 startPosition = heldGift.position;
        Quaternion startRotation = heldGift.rotation;

        for (float time = 0f; time < moveDuration; time += Time.deltaTime)
        {
            float t = Mathf.SmoothStep(0f, 1f, time / moveDuration);
            heldGift.SetPositionAndRotation(
                Vector3.Lerp(startPosition, targetPosition, t),
                Quaternion.Slerp(startRotation, targetRotation, t));
            yield return null;
        }

        heldGift.SetPositionAndRotation(targetPosition, targetRotation);
        moveRoutine = null;
        onDone?.Invoke();
    }

    private void FinishReturnImmediately()
    {
        if (!isReturning) return;

        if (moveRoutine != null)
        {
            StopCoroutine(moveRoutine);
            moveRoutine = null;
        }

        FinishReturn();
    }

    private void FinishReturn()
    {
        heldGift.SetPositionAndRotation(releasePosition, releaseRotation);
        SetPhysicsEnabled(true);

        heldGift = null;
        isReturning = false;
    }

    // While held, the gift must not push the player or fall.
    private void SetPhysicsEnabled(bool enabled)
    {
        if (!enabled)
        {
            colliders = heldGift.GetComponentsInChildren<Collider>();
            heldRigidbody = heldGift.GetComponent<Rigidbody>();
            if (heldRigidbody != null)
                rigidbodyWasKinematic = heldRigidbody.isKinematic;
        }

        foreach (Collider collider in colliders)
            collider.enabled = enabled;

        if (heldRigidbody != null)
            heldRigidbody.isKinematic = enabled ? rigidbodyWasKinematic : true;
    }
}
