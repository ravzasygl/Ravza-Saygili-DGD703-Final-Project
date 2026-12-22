using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Juice for buttons: grows slightly on hover and punches when clicked.
/// Uses unscaled time so it also works while the game is paused.
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Click Punch")]
    [SerializeField] private float punchStrength = 0.15f;
    [SerializeField] private float punchDuration = 0.3f;
    [SerializeField] private int vibrato = 8;

    [Header("Hover")]
    [SerializeField] private float hoverScale = 1.06f;
    [SerializeField] private float hoverDuration = 0.15f;

    private Button button;
    private Vector3 baseScale;
    private bool isHovered;

    private void Awake()
    {
        button = GetComponent<Button>();
        baseScale = transform.localScale;
        button.onClick.AddListener(Punch);
    }

    private void OnDisable()
    {
        transform.DOKill();
        transform.localScale = baseScale;
        isHovered = false;
    }

    public void Punch()
    {
        AudioManager.Play(AudioManager.Sfx.Click, 0.8f);
        transform.DOKill();
        transform.localScale = baseScale * (isHovered ? hoverScale : 1f);
        transform.DOPunchScale(Vector3.one * punchStrength, punchDuration, vibrato, 0.8f)
                 .SetUpdate(true)
                 .SetLink(gameObject);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!button.interactable) return;
        isHovered = true;
        transform.DOKill();
        transform.DOScale(baseScale * hoverScale, hoverDuration).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        transform.DOKill();
        transform.DOScale(baseScale, hoverDuration).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(gameObject);
    }
}
