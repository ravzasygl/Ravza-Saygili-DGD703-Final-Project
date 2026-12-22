using UnityEngine;

/// <summary>
/// Spikes and thorns: touching them costs the player a life.
/// </summary>
public class Hazard : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other) => TryHurt(other);
    private void OnTriggerStay2D(Collider2D other) => TryHurt(other);

    private void TryHurt(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null && GameManager.Instance != null)
            GameManager.Instance.PlayerHurt();
    }
}
