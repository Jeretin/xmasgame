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

    [Header("Speaker Colors")]
    [SerializeField] private Color playerColor = new Color(0.8f, 0.8f, 0.8f);
    [SerializeField] private Color grandmaColor = Color.white;

    public void Show(Speaker speaker, string line)
    {
        text.color = speaker == Speaker.Grandma ? grandmaColor : playerColor;
        text.text = line;
    }

    public void Clear()
    {
        text.text = string.Empty;
    }
}
