using UnityEngine;

[RequireComponent(typeof(Interactable))]
public class Gift : MonoBehaviour
{
    [SerializeField] private GiftData data;

    public GiftData Data => data;
    public bool HasGuessed { get; private set; }
    public bool IsOpened { get; private set; }

    public void Inspect()
    {
        if (data == null)
        {
            Debug.LogWarning($"{name} has no GiftData assigned.", this);
            return;
        }

        string contents = data.Contents != null ? data.Contents.DisplayName : "(none)";
        Debug.Log($"Inspecting {name}: contents = {contents}, final = {data.IsFinal}", this);
    }

    public void MarkGuessed()
    {
        HasGuessed = true;
    }

    public void MarkOpened()
    {
        IsOpened = true;
    }
}
