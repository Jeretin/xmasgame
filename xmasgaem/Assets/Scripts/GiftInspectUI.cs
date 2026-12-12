using UnityEngine;
using UnityEngine.UI;

public class GiftInspectUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Button exitButton;
    [SerializeField] private SubtitleDisplay subtitles;
    [SerializeField] private Button openButton;

    [Header("Gifts")]
    [SerializeField] private GiftManager giftManager;
    [SerializeField, TextArea] private string lockedThought = "Säästän tämän viimeiseksi.";

    [Header("Guessing")]
    [SerializeField] private GuessCatalog catalog;
    [SerializeField] private GuessButton guessButtonPrefab;
    [SerializeField] private Transform guessList;

    [Header("Examine Buttons")]
    [SerializeField] private Button weightButton;
    [SerializeField] private Button shakeButton;
    [SerializeField] private Button squeezeButton;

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

        if (giftManager == null)
            giftManager = FindAnyObjectByType<GiftManager>();

        exitButton.onClick.AddListener(Close);
        openButton.onClick.AddListener(OpenCurrentGift);
        weightButton.onClick.AddListener(() => ShowThought(CurrentGift.Data.WeightThought));
        shakeButton.onClick.AddListener(() => ShowThought(CurrentGift.Data.ShakeThought));
        squeezeButton.onClick.AddListener(() => ShowThought(CurrentGift.Data.SqueezeThought));

        CreateGuessButtons();

        if (!IsOpen)
            panel.SetActive(false);
    }

    public void Open(Gift gift)
    {
        //if (IsOpen) return;

        CurrentGift = gift;
        subtitles.Clear();

        // The gift remembers if it has been guessed, so a returning player can open it right away.
        bool canOpen = giftManager.CanOpen(gift);
        openButton.interactable = gift.HasGuessed && canOpen;

        panel.SetActive(true);
        SetPlayerControl(false);

        // Subtitles can only be shown once the panel is active (typing uses a coroutine).
        if (!canOpen)
            subtitles.Show(Speaker.Player, lockedThought);
    }

    public void Close()
    {
        if (!IsOpen) return;

        CurrentGift = null;
        subtitles.Clear();
        panel.SetActive(false);
        SetPlayerControl(true);
    }

    private void CreateGuessButtons()
    {
        foreach (GuessOption option in catalog.Options)
        {
            GuessButton button = Instantiate(guessButtonPrefab, guessList);
            button.Setup(option, OnGuess);
        }
    }

    private void OnGuess(GuessOption option)
    {
        subtitles.Show(Speaker.Grandma, option.GrandmaReaction);
        CurrentGift.MarkGuessed();
        openButton.interactable = giftManager.CanOpen(CurrentGift);
    }

    private void OpenCurrentGift()
    {
        // The opening animation comes later; for now the gift opens and the view closes.
        giftManager.OpenGift(CurrentGift);
        Close();
    }

    private void ShowThought(string thought)
    {
        subtitles.Show(Speaker.Player, thought);
    }

    private void SetPlayerControl(bool enabled)
    {
        // FirstPersonController locks the cursor when enabled and frees it when disabled.
        playerController.enabled = enabled;
        playerInteractor.enabled = enabled;
    }
}
