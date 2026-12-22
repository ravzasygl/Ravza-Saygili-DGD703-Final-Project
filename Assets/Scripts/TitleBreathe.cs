using DG.Tweening;
using UnityEngine;

/// <summary>
/// Juice for titles: slowly "breathes" by scaling up and down forever.
/// </summary>
public class TitleBreathe : MonoBehaviour
{
    [SerializeField] private float breatheScale = 1.04f;
    [SerializeField] private float breatheDuration = 2.2f;

    private Vector3 baseScale;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        transform.localScale = baseScale;
        transform.DOScale(baseScale * breatheScale, breatheDuration)
                 .SetEase(Ease.InOutSine)
                 .SetLoops(-1, LoopType.Yoyo)
                 .SetUpdate(true)
                 .SetLink(gameObject);
    }

    private void OnDisable()
    {
        transform.DOKill();
        transform.localScale = baseScale;
    }
}
