using System;
using System.Collections;
using UnityEngine;

// Place on an empty child of the player camera. Its position and rotation are where a held gift floats.
public class GiftHolder : MonoBehaviour
{
    [SerializeField] private float moveDuration = 0.35f;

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

    public void Hold(Gift gift)
    {
        // A previous gift may still be on its way down; put it in place right away.
        FinishReturnImmediately();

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

    // Puts the gift back where it was picked up.
    public void Release()
    {
        ReleaseTo(homePosition, homeRotation);
    }

    // Puts the gift down at the given spot, e.g. a claim slot.
    public void ReleaseTo(Transform target)
    {
        ReleaseTo(target.position, target.rotation);
    }

    private void ReleaseTo(Vector3 position, Quaternion rotation)
    {
        if (heldGift == null || isReturning) return;

        releasePosition = position;
        releaseRotation = rotation;
        isReturning = true;
        StartMove(releasePosition, releaseRotation, FinishReturn);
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
