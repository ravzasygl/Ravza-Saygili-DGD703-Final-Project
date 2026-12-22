using DG.Tweening;
using UnityEngine;

/// <summary>
/// A thorn that slides back and forth (used from Level 3).
/// </summary>
public class MovingHazard : MonoBehaviour
{
    [SerializeField] private Vector2 travel = new Vector2(4f, 0f);
    [SerializeField] private float duration = 1.6f;

    private void Start()
    {
        transform.DOMove(transform.position + (Vector3)travel, duration)
                 .SetEase(Ease.InOutSine)
                 .SetLoops(-1, LoopType.Yoyo)
                 .SetLink(gameObject);
    }
}
