using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

// Moves the camera to a hand-placed shot after the last gift is claimed.
// Hook Play to GiftManager's On All Gifts Claimed. From then on the player has no control.
public class FinalGiftCameraShot : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera targetCamera;
    [Tooltip("Empty object placed where the camera should end up, facing the last gift.")]
    [SerializeField] private Transform shotPoint;
    [Tooltip("What the camera turns to face before moving, e.g. the last claim slot. Empty: turns to the shot point's rotation.")]
    [SerializeField] private Transform focusTarget;
    [SerializeField] private FirstPersonController playerController;
    [SerializeField] private PlayerInteractor playerInteractor;

    [Header("Timing")]
    [Tooltip("Lets the gift settle into its slot before the camera moves.")]
    [SerializeField] private float startDelay = 0.5f;
    [SerializeField] private float rotateDuration = 1f;
    [Tooltip("Pause between turning and moving.")]
    [SerializeField] private float pauseAfterRotate = 0.2f;
    [SerializeField, FormerlySerializedAs("duration")] private float moveDuration = 2f;
    [SerializeField] private AnimationCurve easing = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Zoom")]
    [SerializeField] private float targetFieldOfView = 40f;

    [SerializeField] private UnityEvent onShotFinished;

    private bool hasPlayed;

    private void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        if (playerController == null)
            playerController = FindAnyObjectByType<FirstPersonController>();

        if (playerInteractor == null)
            playerInteractor = FindAnyObjectByType<PlayerInteractor>();
    }

    public void Play()
    {
        if (hasPlayed) return;

        if (shotPoint == null)
        {
            Debug.LogWarning("FinalGiftCameraShot has no shot point.", this);
            return;
        }

        hasPlayed = true;
        RemovePlayerControl();
        StartCoroutine(PlayShot());
    }

    private IEnumerator PlayShot()
    {
        yield return new WaitForSeconds(startDelay);

        // The inspect view may have touched the cursor after Play was called.
        RemovePlayerControl();

        Transform cameraTransform = targetCamera.transform;
        Vector3 startPosition = cameraTransform.position;
        Quaternion startRotation = cameraTransform.rotation;
        float startFieldOfView = targetCamera.fieldOfView;

        // 1. Turn in place towards the spot.
        Quaternion facingRotation = focusTarget != null
            ? Quaternion.LookRotation(focusTarget.position - startPosition)
            : shotPoint.rotation;

        for (float time = 0f; time < rotateDuration; time += Time.deltaTime)
        {
            float t = easing.Evaluate(time / rotateDuration);
            cameraTransform.rotation = Quaternion.Slerp(startRotation, facingRotation, t);
            yield return null;
        }

        cameraTransform.rotation = facingRotation;

        if (pauseAfterRotate > 0f)
            yield return new WaitForSeconds(pauseAfterRotate);

        // 2. Move closer while settling into the final framing and zooming in.
        for (float time = 0f; time < moveDuration; time += Time.deltaTime)
        {
            float t = easing.Evaluate(time / moveDuration);
            cameraTransform.SetPositionAndRotation(
                Vector3.Lerp(startPosition, shotPoint.position, t),
                Quaternion.Slerp(facingRotation, shotPoint.rotation, t));
            targetCamera.fieldOfView = Mathf.Lerp(startFieldOfView, targetFieldOfView, t);
            yield return null;
        }

        cameraTransform.SetPositionAndRotation(shotPoint.position, shotPoint.rotation);
        targetCamera.fieldOfView = targetFieldOfView;

        onShotFinished.Invoke();
    }

    private void RemovePlayerControl()
    {
        if (playerController != null)
            playerController.enabled = false;

        if (playerInteractor != null)
            playerInteractor.enabled = false;

        // Disabling the controller frees the cursor; nothing is clickable anymore, so hide it.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
