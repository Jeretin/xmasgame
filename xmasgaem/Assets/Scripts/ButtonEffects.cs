using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonEffects : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    Vector3 startScale;

    private AudioSource buttonAudioSource;
    [SerializeField] private AudioClip hoverSound;

    void Awake()
    {
        startScale = transform.localScale;
        buttonAudioSource = GetComponent<AudioSource>();
    }

    void OnDisable()
    {
        LeanTween.cancel(gameObject);
        transform.localScale = startScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (buttonAudioSource != null && hoverSound != null)
        {
            buttonAudioSource.pitch = Random.Range(0.9f, 1.1f);
            buttonAudioSource.PlayOneShot(hoverSound);
        }

        LeanTween.cancel(gameObject);
        LeanTween.scale(gameObject, startScale * 1.1f, 0.2f).setEaseInOutSine();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        LeanTween.cancel(gameObject);
        LeanTween.scale(gameObject, startScale, 0.2f).setEaseInOutSine();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        LeanTween.cancel(gameObject);
        transform.localScale = startScale * 0.9f;
        LeanTween.scale(gameObject, startScale * 1.1f, 0.4f).setEaseOutElastic();
    }
}