using UnityEngine;

[CreateAssetMenu(fileName = "GiftData", menuName = "Gifts/Gift Data")]
public class GiftData : ScriptableObject
{
    // The model that appears inside the package when it opens. Leave empty to keep the package.
    [SerializeField] private GameObject contentPrefab;

    [Header("Player Thoughts")]
    [SerializeField, TextArea] private string weightThought;
    [SerializeField, TextArea] private string shakeThought;
    [SerializeField, TextArea] private string squeezeThought;

    [Header("Order")]
    [SerializeField] private bool isFinal;

    public GameObject ContentPrefab => contentPrefab;
    public string WeightThought => weightThought;
    public string ShakeThought => shakeThought;
    public string SqueezeThought => squeezeThought;
    public bool IsFinal => isFinal;
}
