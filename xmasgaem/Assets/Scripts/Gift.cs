using UnityEngine;

[RequireComponent(typeof(Interactable))]
public class Gift : MonoBehaviour
{
    [SerializeField] private GiftData data;
    [SerializeField] private GiftInspectUI inspectUI;

    public GiftData Data => data;
    public bool HasGuessed { get; private set; }
    public bool IsOpened { get; private set; }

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
    }
}
