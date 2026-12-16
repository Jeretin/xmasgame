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

    [Header("Claim Slot Placement")]
    [Tooltip("Keep the content prefab's own root rotation on top of the slot's, e.g. a bottle stood upright.")]
    [SerializeField] private bool keepContentRotation = true;
    [Tooltip("Lift the object so its bottom rests on the slot. Off: its pivot goes exactly to the slot.")]
    [SerializeField] private bool placeBottomOnSlot = true;

    public GameObject ContentPrefab => contentPrefab;
    public string WeightThought => weightThought;
    public string ShakeThought => shakeThought;
    public string SqueezeThought => squeezeThought;
    public bool IsFinal => isFinal;
    public bool KeepContentRotation => keepContentRotation;
    public bool PlaceBottomOnSlot => placeBottomOnSlot;
}
