using UnityEngine;
using UnityEngine.Events;

public class GiftManager : MonoBehaviour
{
    [SerializeField] private UnityEvent onAllGiftsOpened;

    private Gift[] gifts;

    public int OpenedCount { get; private set; }
    public int TotalCount => gifts.Length;

    private void Awake()
    {
        gifts = FindObjectsByType<Gift>(FindObjectsSortMode.None);
    }

    public bool CanOpen(Gift gift)
    {
        if (gift.IsOpened) return false;
        if (!gift.Data.IsFinal) return true;

        // The final gift can only be opened once every other gift is open.
        foreach (Gift other in gifts)
        {
            if (other != gift && !other.IsOpened)
                return false;
        }

        return true;
    }

    public void OpenGift(Gift gift)
    {
        if (!CanOpen(gift)) return;

        gift.MarkOpened();
        OpenedCount++;
        Debug.Log($"Opened {gift.name} ({OpenedCount}/{TotalCount})", gift);

        if (OpenedCount == TotalCount)
            onAllGiftsOpened.Invoke();
    }
}
