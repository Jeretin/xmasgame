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

    private Animator animator;

    public GiftData Data => data;
    public bool HasGuessed { get; private set; }
    public bool IsOpened { get; private set; }
    public bool IsOpenAnimationFinished { get; private set; }
    public bool IsClaimed { get; private set; }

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

        animator.SetTrigger(OpenTrigger);
        StartCoroutine(WaitForOpenAnimation());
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
        OpenAnimationFinished?.Invoke();
    }

    public void MarkClaimed()
    {
        IsClaimed = true;
    }
}
