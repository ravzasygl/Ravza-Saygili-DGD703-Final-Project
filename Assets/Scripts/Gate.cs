using DG.Tweening;
using UnityEngine;

/// <summary>
/// The old gate at the end of a level. Opens (with a glow pulse) when every feather is collected;
/// entering it while open finishes the level.
/// </summary>
public class Gate : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite closedSprite;
    [SerializeField] private Sprite openSprite;

    private bool isOpen;

    public void Unlock()
    {
        if (isOpen) return;
        isOpen = true;
        spriteRenderer.sprite = openSprite;
        AudioManager.Play(AudioManager.Sfx.DoorOpen);

        Vector3 baseScale = transform.localScale;
        transform.DOPunchScale(Vector3.one * 0.3f, 0.5f, 6, 0.8f).SetLink(gameObject)
                 .OnComplete(() => transform.DOScale(baseScale * 1.07f, 0.8f)
                                            .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject));
    }

    private void OnTriggerEnter2D(Collider2D other) => TryEnter(other);
    private void OnTriggerStay2D(Collider2D other) => TryEnter(other);

    private void TryEnter(Collider2D other)
    {
        if (isOpen && other.GetComponent<PlayerController>() != null && GameManager.Instance != null)
            GameManager.Instance.ReachGate();
    }
}
