using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Put on the postcard Image. Hidden until Show, then zooms in from almost nothing.
// Keep the object active: coroutines cannot run on an inactive object.
[RequireComponent(typeof(Image))]
public class PostcardReveal : MonoBehaviour
{
    [Tooltip("How long the screen stays black before the card appears.")]
    [SerializeField] private float delayBeforeShow = 0.5f;
    [SerializeField] private float zoomDuration = 1.5f;
    [Tooltip("Scale at the start; small enough not to be noticed.")]
    [SerializeField] private float startScale = 0.01f;
    [SerializeField] private float endScale = 1f;
    [Tooltip("May go above 1 near the end for a small overshoot.")]
    [SerializeField] private AnimationCurve zoomCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [Tooltip("Z rotation at the start; the card straightens while it grows. 0 = no spin.")]
    [SerializeField] private float startRotation = 0f;

    [Tooltip("Inactive button that is switched on once the card is fully shown.")]
    [SerializeField] private GameObject exitButton;

    [SerializeField] private UnityEvent onShown;

    private Image image;
    private bool hasShown;

    private void Awake()
    {
        image = GetComponent<Image>();
        image.raycastTarget = false;
        image.enabled = false;
    }

    public void Show()
    {
        if (hasShown) return;

        hasShown = true;
        StartCoroutine(Zoom());
    }

    private IEnumerator Zoom()
    {
        if (delayBeforeShow > 0f)
            yield return new WaitForSeconds(delayBeforeShow);

        ApplyProgress(0f);
        image.enabled = true;

        for (float time = 0f; time < zoomDuration; time += Time.deltaTime)
        {
            // Unclamped on purpose so the curve can overshoot.
            ApplyProgress(zoomCurve.Evaluate(time / zoomDuration));
            yield return null;
        }

        ApplyProgress(1f);

        if (exitButton != null)
        {
            exitButton.SetActive(true);

            // The final shot locked and hid the cursor; the button has to be clickable.
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        onShown.Invoke();
    }

    private void ApplyProgress(float t)
    {
        transform.localScale = Vector3.one * Mathf.LerpUnclamped(startScale, endScale, t);
        transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpUnclamped(startRotation, 0f, t));
    }
}
