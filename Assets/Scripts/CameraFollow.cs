using UnityEngine;

/// <summary>
/// Smoothly follows the player horizontally and stays inside the level's left/right limits.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothing = 6f;
    [SerializeField] private float lookAhead = 1.5f;

    private Camera cam;
    private float minX, maxX = 40f;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    public void SetBounds(float min, float max)
    {
        minX = min;
        maxX = max;
    }

    public void SnapToTarget()
    {
        if (cam == null) cam = GetComponent<Camera>();
        transform.position = new Vector3(TargetX(), transform.position.y, transform.position.z);
    }

    private float TargetX()
    {
        float halfWidth = cam.orthographicSize * cam.aspect;
        float x = target.position.x + lookAhead;
        if (maxX - minX <= halfWidth * 2f) return (minX + maxX) * 0.5f;
        return Mathf.Clamp(x, minX + halfWidth, maxX - halfWidth);
    }

    private void LateUpdate()
    {
        if (target == null) return;
        float x = Mathf.Lerp(transform.position.x, TargetX(), 1f - Mathf.Exp(-smoothing * Time.deltaTime));
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }
}
