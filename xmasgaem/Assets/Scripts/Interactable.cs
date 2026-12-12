using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [Header("Highlight")]
    [SerializeField] private float focusScaleMultiplier = 1.1f;
    [SerializeField] private float scaleSpeed = 10f;

    [Header("Events")]
    [SerializeField] private UnityEvent onInteract;

    private Vector3 originalScale;
    private bool isFocused;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    private void OnDisable()
    {
        isFocused = false;
        transform.localScale = originalScale;
    }

    private void Update()
    {
        Vector3 targetScale = isFocused ? originalScale * focusScaleMultiplier : originalScale;
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, scaleSpeed * Time.deltaTime);
    }

    public void SetFocused(bool focused)
    {
        isFocused = focused;
    }

    public void Interact()
    {
        onInteract?.Invoke();
    }
}
