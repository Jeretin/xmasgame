using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GuessCatalog", menuName = "Gifts/Guess Catalog")]
public class GuessCatalog : ScriptableObject
{
    [SerializeField] private List<GuessOption> options = new List<GuessOption>();

    public IReadOnlyList<GuessOption> Options => options;
}
