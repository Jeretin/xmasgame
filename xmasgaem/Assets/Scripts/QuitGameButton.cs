using UnityEngine;
using UnityEngine.UI;

// Put on a Button: clicking it closes the game. In the editor it stops Play mode instead.
// Hooks itself to the button, so nothing needs to be added to On Click.
[RequireComponent(typeof(Button))]
public class QuitGameButton : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(Quit);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
