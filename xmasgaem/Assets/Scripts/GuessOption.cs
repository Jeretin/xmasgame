using UnityEngine;

[CreateAssetMenu(fileName = "GuessOption", menuName = "Gifts/Guess Option")]
public class GuessOption : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField, TextArea] private string grandmaReaction;

    public string DisplayName => displayName;
    public string GrandmaReaction => grandmaReaction;
}
