using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Interactable), typeof(Animator))]
public class Gift : MonoBehaviour
{
    private static readonly string OpenTrigger = "Open";

    [SerializeField] private GiftData data;
    [SerializeField] private GiftInspectUI inspectUI;

    [Header("Open Animation")]
    [SerializeField] private string openStateName = "Armature|OpenAnim";
    // Safety net: if the state is never reached or finished, continue anyway so the player is not stuck.
    [SerializeField] private float openAnimationTimeout = 5f;

    [Header("Content")]
    // Empty child inside the package where the content appears. Uses the gift itself if empty.
    [SerializeField] private Transform contentSocket;

    private Animator animator;

    public GiftData Data => data;
    // The spawned content, or null if the gift has no content prefab or is not open yet.
    public Transform Content { get; private set; }
    public bool HasGuessed { get; private set; }
    public bool IsOpened { get; private set; }
    public bool IsOpenAnimationFinished { get; private set; }
    public bool IsClaimed { get; private set; }

    public void PlayShake() => animator.SetTrigger("Shake");
    public void PlaySqueeze() => animator.SetTrigger("Squeeze");

    // How the claimed object should sit on a claim slot, relative to the slot's rotation:
    // the content prefab's own root rotation (e.g. a bottle stood upright), or none for the package.
    public Quaternion RestingRotation =>
        Content != null && data.KeepContentRotation ? data.ContentPrefab.transform.rotation : Quaternion.identity;

    public event Action OpenAnimationFinished;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        // The gift is a prefab, so it cannot reference the scene's UI directly.
        // The UI hides itself when the game starts, so inactive objects must be searched too.
        if (inspectUI == null)
            inspectUI = FindAnyObjectByType<GiftInspectUI>(FindObjectsInactive.Include);
    }

    public void Inspect()
    {
        if (data == null)
        {
            Debug.LogWarning($"{name} has no GiftData assigned.", this);
            return;
        }

        inspectUI.Open(this);
    }

    public void MarkGuessed()
    {
        HasGuessed = true;
    }

    public void MarkOpened()
    {
        IsOpened = true;

        // An opened gift can no longer be inspected.
        GetComponent<Interactable>().enabled = false;

        SpawnContent();
        animator.SetTrigger(OpenTrigger);
        StartCoroutine(WaitForOpenAnimation());
    }

    // The content is created inside the closed package, so it is revealed as the lid opens.
    private void SpawnContent()
    {
        if (data.ContentPrefab == null) return;

        Transform socket = contentSocket != null ? contentSocket : transform;
        Content = Instantiate(data.ContentPrefab, socket).transform;

        // The gift is in the player's hand: the content must not push the player or fall.
        foreach (Collider collider in Content.GetComponentsInChildren<Collider>())
            collider.enabled = false;

        foreach (Rigidbody body in Content.GetComponentsInChildren<Rigidbody>())
            body.isKinematic = true;
    }

    private IEnumerator WaitForOpenAnimation()
    {
        float elapsed = 0f;

        while (true)
        {
            // The state changes on the frame after the trigger, so check from the next frame on.
            yield return null;
            elapsed += Time.deltaTime;

            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
            if (state.IsName(openStateName) && state.normalizedTime >= 1f && !animator.IsInTransition(0))
                break;

            if (elapsed >= openAnimationTimeout)
            {
                Debug.LogWarning($"{name}: open animation state '{openStateName}' did not finish within {openAnimationTimeout} s. Check the state name.", this);
                break;
            }
        }

        IsOpenAnimationFinished = true;

        // Free the content from the package so it stays when the package disappears.
        if (Content != null)
            Content.SetParent(null, true);

        // Listeners (the inspect view) take the content into hand here.
        OpenAnimationFinished?.Invoke();

        // Hide rather than destroy: the Gift component keeps its state for GiftManager.
        // This stops this coroutine, so it must be the last step.
        if (Content != null)
            gameObject.SetActive(false);
    }

    public void MarkClaimed()
    {
        IsClaimed = true;
    }
}
