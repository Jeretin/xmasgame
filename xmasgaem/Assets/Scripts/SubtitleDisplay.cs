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

        text.color = speaker == Speaker.Grandma ? grandmaColor : playerColor;
        text.text = line;
        typingRoutine = StartCoroutine(TypeText());
    }

    public void Clear()
    {
        StopTyping();
        text.text = string.Empty;
    }

    private IEnumerator TypeText()
    {
        // The whole line is set at once and revealed gradually, so line wrapping does not jump.
        text.maxVisibleCharacters = 0;
        text.ForceMeshUpdate();
        int totalCharacters = text.textInfo.characterCount;

        float delay = 1f / charactersPerSecond;
        for (int visible = 1; visible <= totalCharacters; visible++)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.clip = text.color == grandmaColor ? grandmaVoice : childVoice;
            audioSource.PlayOneShot(audioSource.clip);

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
