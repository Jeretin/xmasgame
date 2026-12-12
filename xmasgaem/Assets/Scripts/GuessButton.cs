using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class GuessButton : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    public void Setup(GuessOption option, Action<GuessOption> onClicked)
    {
        if (label == null)
            label = GetComponentInChildren<TMP_Text>();

        label.text = option.DisplayName;
        GetComponent<Button>().onClick.AddListener(() => onClicked(option));
    }
}
