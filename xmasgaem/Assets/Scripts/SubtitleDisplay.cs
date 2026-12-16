using System.Collections;
using TMPro;
using UnityEngine;

public enum Speaker
{
    Player,
    Grandma
}

public class SubtitleDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private float charactersPerSecond = 40f;

    [Header("Speaker Names")]
    [Tooltip("Shown before every line, e.g. \"You: It's a blanket!\"")]
    [SerializeField] private string playerName = "You";
    [SerializeField] private string grandmaName = "Grandma";
    [SerializeField] private bool boldNames = true;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip childVoice;
    [SerializeField] private AudioClip grandmaVoice;

    [Header("Speaker Colors")]
    [SerializeField] private Color playerColor = new Color(0.8f, 0.8f, 0.8f);
    [SerializeField] private Color grandmaColor = Color.white;

    private Coroutine typingRoutine;

    // Must be called while the subtitle object is active, because typing runs in a coroutine.
    public void Show(Speaker speaker, string line)
    {
        StopTyping();

        bool isGrandma = speaker == Speaker.Grandma;
        string prefix = (isGrandma ? grandmaName : playerName) + ": ";

        text.color = isGrandma ? grandmaColor : playerColor;
        text.text = (boldNames ? $"<b>{prefix}</b>" : prefix) + line;

        // Tags are not counted as visible characters, so the plain prefix length is what to show at once.
        typingRoutine = StartCoroutine(TypeText(prefix.Length, isGrandma ? grandmaVoice : childVoice));
    }

    public void Clear()
    {
        StopTyping();
        text.text = string.Empty;
    }

    // The name is shown right away; only the line itself is typed out with the voice.
    private IEnumerator TypeText(int alreadyVisible, AudioClip voice)
    {
        // The whole line is set at once and revealed gradually, so line wrapping does not jump.
        text.maxVisibleCharacters = alreadyVisible;
        text.ForceMeshUpdate();
        int totalCharacters = text.textInfo.characterCount;

        float delay = 1f / charactersPerSecond;
        for (int visible = alreadyVisible + 1; visible <= totalCharacters; visible++)
        {
            if (audioSource != null && voice != null)
            {
                audioSource.pitch = Random.Range(0.9f, 1.1f);
                audioSource.PlayOneShot(voice);
            }

            yield return new WaitForSeconds(delay);
            text.maxVisibleCharacters = visible;
        }

        typingRoutine = null;
    }

    private void StopTyping()
    {
        if (typingRoutine != null)
        {
            StopCoroutine(typingRoutine);
            typingRoutine = null;
        }

        // Show the full text again in case typing was interrupted.
        text.maxVisibleCharacters = int.MaxValue;
    }
}
