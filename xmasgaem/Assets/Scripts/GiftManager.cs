using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

public class GiftManager : MonoBehaviour
{
    // Filled in order: the first claimed gift goes to the first slot, and so on.
    [SerializeField] private List<Transform> claimSlots = new List<Transform>();
    [SerializeField, FormerlySerializedAs("onAllGiftsOpened")] private UnityEvent onAllGiftsClaimed;

    private Gift[] gifts;

    public int OpenedCount { get; private set; }
    public int ClaimedCount { get; private set; }
    public int TotalCount => gifts.Length;
    public bool AllClaimed => ClaimedCount == TotalCount;

    private void Awake()
    {
        gifts = FindObjectsByType<Gift>(FindObjectsSortMode.None);

        if (claimSlots.Count < gifts.Length)
            Debug.LogWarning($"GiftManager has {claimSlots.Count} claim slots for {gifts.Length} gifts.", this);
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
    }

    // Marks the gift claimed and returns the slot it should move to (null if there are no slots left).
    public Transform ClaimGift(Gift gift)
    {
        if (gift.IsClaimed) return null;

        Transform slot = ClaimedCount < claimSlots.Count ? claimSlots[ClaimedCount] : null;

        gift.MarkClaimed();
        ClaimedCount++;
        Debug.Log($"Claimed {gift.name} ({ClaimedCount}/{TotalCount})", gift);

        if (AllClaimed)
            onAllGiftsClaimed.Invoke();

        return slot;
    }
}
