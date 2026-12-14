using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Put on a full-screen Image under the HUD, as its last child so it draws on top.
// Fades the image in, e.g. to black after the final camera shot.
[RequireComponent(typeof(Image))]
public class ScreenFader : MonoBehaviour
{
    [Tooltip("How long the finished shot is shown before the fade starts.")]
    [SerializeField] private float delayBeforeFade = 1f;
    [SerializeField] private float fadeDuration = 2f;
    [SerializeField] private AnimationCurve fadeCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
    [SerializeField] private Color fadeColor = Color.black;

    [SerializeField] private UnityEvent onFadeFinished;

    private Image image;
    private Coroutine fadeRoutine;

    private void Awake()
    {
        image = GetComponent<Image>();

        // The fade must never catch clicks meant for the UI below it.
        image.raycastTarget = false;
        SetAlpha(0f);
    }

    public void FadeOut()
    {
        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(Fade());
    }

    private IEnumerator Fade()
    {
        if (delayBeforeFade > 0f)
            yield return new WaitForSeconds(delayBeforeFade);

        float startAlpha = image.color.a;

        for (float time = 0f; time < fadeDuration; time += Time.deltaTime)
        {
            SetAlpha(Mathf.Lerp(startAlpha, fadeColor.a, fadeCurve.Evaluate(time / fadeDuration)));
            yield return null;
        }

        SetAlpha(fadeColor.a);
        fadeRoutine = null;
        onFadeFinished.Invoke();
    }

    private void SetAlpha(float alpha)
    {
        Color color = fadeColor;
        color.a = alpha;
        image.color = color;
    }
}
