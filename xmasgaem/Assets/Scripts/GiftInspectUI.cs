using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GiftInspectUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Button exitButton;
    [SerializeField] private SubtitleDisplay subtitles;
    [SerializeField] private Button openButton;
    [SerializeField] private TMP_Text openButtonLabel;
    [SerializeField] private string openText = "Open";
    [SerializeField] private string claimText = "Claim";

    [Header("Gifts")]
    [SerializeField] private GiftManager giftManager;
    [SerializeField, TextArea] private string lockedThought = "I'll open this last";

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
    [SerializeField] private GiftHolder giftHolder;

    [Header("Rotate Hint")]
    [Tooltip("Shown when opened content is in hand, until the player turns something for the first time.")]
    [SerializeField] private GameObject rotateHint;

    private bool hasLearnedRotation;

    private readonly List<Button> guessButtons = new List<Button>();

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

        if (giftHolder == null)
            giftHolder = FindAnyObjectByType<GiftHolder>();

        if (openButtonLabel == null)
            openButtonLabel = openButton.GetComponentInChildren<TMP_Text>();

        giftHolder.Rotated += OnContentRotated;
        SetRotateHintVisible(false);

        exitButton.onClick.AddListener(OnExitButton);
        openButton.onClick.AddListener(OnOpenButton);
        weightButton.onClick.AddListener(() => ShowThought(CurrentGift.Data.WeightThought));

        shakeButton.onClick.AddListener(() =>
        {
            CurrentGift.PlayShake();
            ShowThought(CurrentGift.Data.ShakeThought);
        });

        squeezeButton.onClick.AddListener(() =>
        {
            CurrentGift.PlaySqueeze();
            ShowThought(CurrentGift.Data.SqueezeThought);
        });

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
        exitButton.interactable = true;
        SetExamineAndGuessInteractable(true);

        panel.SetActive(true);

        // Set after activation: on the first open the label is found in Awake.
        openButtonLabel.text = openText;
        SetPlayerControl(false);
        giftHolder.Hold(gift);

        // Subtitles can only be shown once the panel is active (typing uses a coroutine).
        if (!canOpen)
            subtitles.Show(Speaker.Player, lockedThought);
    }

    // Closes the view without opening; the gift goes back where it was.
    public void Close()
    {
        if (!IsOpen) return;

        giftHolder.Release();
        HideView();
    }

    private void HideView()
    {
        CurrentGift = null;
        giftHolder.SetRotatable(false);
        SetRotateHintVisible(false);
        subtitles.Clear();
        panel.SetActive(false);

        // After the last claim the ending takes over and the player never gets control back.
        SetPlayerControl(!giftManager.AllClaimed);
    }

    private void OnShakeButton()
    {
        CurrentGift.PlayShake();
        ShowThought(CurrentGift.Data.ShakeThought);
    }

    private void OnSqueezeButton()
    {
        CurrentGift.PlaySqueeze();
        ShowThought(CurrentGift.Data.SqueezeThought);
    }

    private void OnOpenButton()
    {
        if (CurrentGift.IsOpened)
            Claim();
        else
            OpenCurrentGift();
    }

    // Once the gift is open, the exit button claims it too.
    private void OnExitButton()
    {
        if (CurrentGift.IsOpened)
            Claim();
        else
            Close();
    }

    private void CreateGuessButtons()
    {
        foreach (GuessOption option in catalog.Options)
        {
            GuessButton button = Instantiate(guessButtonPrefab, guessList);
            button.Setup(option, OnGuess);
            guessButtons.Add(button.GetComponent<Button>());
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
        // The gift stays in hand so the opening animation plays in front of the player.
        // Every button stays locked until the animation has finished.
        giftManager.OpenGift(CurrentGift);
        openButtonLabel.text = claimText;
        openButton.interactable = false;
        exitButton.interactable = false;
        SetExamineAndGuessInteractable(false);

        CurrentGift.OpenAnimationFinished += OnOpenAnimationFinished;
    }

    private void OnOpenAnimationFinished()
    {
        CurrentGift.OpenAnimationFinished -= OnOpenAnimationFinished;

        // The package is about to disappear; the content takes its place in hand.
        if (CurrentGift.Content != null)
        {
            giftHolder.SwapHeld(CurrentGift.Content);

            // Only the content can be turned around, never the package.
            giftHolder.SetRotatable(true);
            SetRotateHintVisible(!hasLearnedRotation);
        }

        // The player reacts to what came out of the package.
        if (!string.IsNullOrEmpty(CurrentGift.Data.OpenedThought))
            ShowThought(CurrentGift.Data.OpenedThought);

        openButton.interactable = true;
        exitButton.interactable = true;
    }

    private void Claim()
    {
        Transform slot = giftManager.ClaimGift(CurrentGift);

        if (slot != null)
            giftHolder.ReleaseTo(slot, CurrentGift.RestingRotation, CurrentGift.Data.PlaceBottomOnSlot);
        else
            giftHolder.Release();

        HideView();
    }

    // Once the player has turned something, they know how; the hint is not shown again.
    private void OnContentRotated()
    {
        hasLearnedRotation = true;
        SetRotateHintVisible(false);
    }

    private void SetRotateHintVisible(bool visible)
    {
        if (rotateHint != null)
            rotateHint.SetActive(visible);
    }

    private void SetExamineAndGuessInteractable(bool interactable)
    {
        weightButton.interactable = interactable;
        shakeButton.interactable = interactable;
        squeezeButton.interactable = interactable;

        foreach (Button button in guessButtons)
            button.interactable = interactable;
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
