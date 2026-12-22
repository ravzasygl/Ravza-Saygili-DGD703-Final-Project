using DG.Tweening;
using UnityEngine;

/// <summary>
/// A lost raven feather. Floats up and down; when the player touches it,
/// it is collected with a small pop and fade.
/// </summary>
public class Feather : MonoBehaviour
{
    [SerializeField] private float floatHeight = 0.25f;
    [SerializeField] private float floatDuration = 1.1f;

    private bool collected;
    private Vector3 baseScale;

    private void Start()
    {
        baseScale = transform.localScale;
        transform.DOMoveY(transform.position.y + floatHeight, floatDuration)
                 .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        transform.DORotate(new Vector3(0, 0, 8f), floatDuration * 1.3f)
                 .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || other.GetComponent<PlayerController>() == null) return;
        if (GameManager.Instance == null || !GameManager.Instance.CanPlayerMove) return;

        collected = true;
        GetComponent<Collider2D>().enabled = false;
        GameManager.Instance.CollectFeather();

        transform.DOKill();
        var spriteRenderer = GetComponent<SpriteRenderer>();
        Sequence pop = DOTween.Sequence().SetLink(gameObject);
        pop.Append(transform.DOScale(baseScale * 1.7f, 0.25f).SetEase(Ease.OutBack));
        pop.Join(transform.DOMoveY(transform.position.y + 0.6f, 0.25f));
        pop.Join(spriteRenderer.DOFade(0f, 0.3f));
        pop.OnComplete(() => gameObject.SetActive(false));
    }
}
