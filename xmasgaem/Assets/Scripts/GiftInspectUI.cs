using UnityEngine;
using UnityEngine.UI;

public class GiftInspectUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Button exitButton;

    [Header("Player")]
    [SerializeField] private FirstPersonController playerController;
    [SerializeField] private PlayerInteractor playerInteractor;

    public Gift CurrentGift { get; private set; }
    public bool IsOpen => CurrentGift != null;

    private void Awake()
    {
        if (playerController == null)
            playerController = FindAnyObjectByType<FirstPersonController>();

        if (playerInteractor == null)
            playerInteractor = FindAnyObjectByType<PlayerInteractor>();

        exitButton.onClick.AddListener(Close);

        if (!IsOpen)
            panel.SetActive(false);
    }

    public void Open(Gift gift)
    {
        //if (IsOpen) return;

        CurrentGift = gift;

        panel.SetActive(true);
        SetPlayerControl(false);
    }

    public void Close()
    {
        if (!IsOpen) return;

        CurrentGift = null;
        panel.SetActive(false);
        SetPlayerControl(true);
    }

    private void SetPlayerControl(bool enabled)
    {
        // FirstPersonController locks the cursor when enabled and frees it when disabled.
        playerController.enabled = enabled;
        playerInteractor.enabled = enabled;
    }
}
