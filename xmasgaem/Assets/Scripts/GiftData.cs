using UnityEngine;

[CreateAssetMenu(fileName = "GiftData", menuName = "Gifts/Gift Data")]
public class GiftData : ScriptableObject
{
    [SerializeField] private GuessOption contents;

    [Header("Player Thoughts")]
    [SerializeField, TextArea] private string weightThought;
    [SerializeField, TextArea] private string shakeThought;
    [SerializeField, TextArea] private string squeezeThought;

    [Header("Order")]
    [SerializeField] private bool isFinal;

    public GuessOption Contents => contents;
    public string WeightThought => weightThought;
    public string ShakeThought => shakeThought;
    public string SqueezeThought => squeezeThought;
    public bool IsFinal => isFinal;
}
